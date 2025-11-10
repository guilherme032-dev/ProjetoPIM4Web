using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetoPIM4Web.Data;
using ProjetoPIM4Web.Models;
using ProjetoPIM4Web.Services;
using System.Linq;
using System.Threading.Tasks;
using static ProjetoPIM4Web.Models.Call;

namespace ProjetoPIM4Web.Controllers
{
    [Authorize] // Apenas usuários logados podem acessar
    public class CallRequestController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Users> _userManager;
        private readonly OllamaAssistant _ollamaAssistant;

        public CallRequestController(AppDbContext context, UserManager<Users> userManager, OllamaAssistant ollamaAssistant)
        {
            _context = context;
            _userManager = userManager;
            _ollamaAssistant = ollamaAssistant;
        }

        // GET: CallRequest/Index
        // Interface principal para o funcionário abrir um chamado com auxílio da IA
        public async Task<IActionResult> Index()
        {
            // Prepara os dados para o formulário de chamado
            ViewData["ProductServiceId"] = new SelectList(_context.Products, "Id", "ProductName");

            // Retorna a view com o formulário de chamado e a interface de chat
            return View();
        }

        // POST: CallRequest/Chat
        // Endpoint para comunicação com o assistente de IA
        [HttpPost]
        public async Task<IActionResult> Chat([FromBody] ChatMessageModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Message))
            {
                return Json(new { response = "Por favor, digite sua dúvida." });
            }

            var response = await _ollamaAssistant.GetAssistanceAsync(model.Message);
            return Json(new { response = response });
        }

        // ---------- NOVO: endpoint AJAX para criar chamado via JSON ----------
        // POST: CallRequest/CreateAjax
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAjax([FromBody] CreateCallModel model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Description))
                return BadRequest(new { success = false, error = "Descrição vazia." });

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized(new { success = false, error = "Usuário não encontrado." });

            // 1. Preenchimento Automático dos Campos
            var call = new Call
            {
                Description = model.Description,
                UserId = user.Id,
                OpenedDate = System.DateTime.Now,
                Status = CallStatus.Pendente, // Status inicial: Pendente
                // Título: Usa as primeiras 50 letras da descrição
                Title = "Chamado Rápido - " + model.Description.Substring(0, Math.Min(model.Description.Length, 50)),
                Priority = "Baixa" // Prioridade padrão
            };

            // 2. Tenta obter o primeiro ProductServiceId disponível
            var defaultProductService = await _context.Products.FirstOrDefaultAsync();
            call.ProductServiceId = defaultProductService?.Id ?? 1; // Usa o primeiro ID ou 1 como fallback

            // 3. Salva no banco de dados
            _context.Calls.Add(call);
            await _context.SaveChangesAsync();

            return Json(new { success = true, callId = call.Id });
        }
        // --------------------------------------------------------------------


        // POST: CallRequest/Create
        // Cria um novo chamado no banco de dados a partir de uma descrição simples.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string description)
        {
            // 1. Validação da Descrição
            if (string.IsNullOrWhiteSpace(description))
            {
                TempData["ErrorMessage"] = "A descrição do chamado não pode ser vazia.";
                return RedirectToAction(nameof(Index));
            }

            // 2. Obtenção do Usuário Logado
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["ErrorMessage"] = $"Não foi possível carregar o usuário com ID '{_userManager.GetUserId(User)}'.";
                return RedirectToAction(nameof(Index));
            }

            // 3. Preenchimento Automático dos Campos
            var call = new Call
            {
                Description = description,
                UserId = user.Id,
                OpenedDate = System.DateTime.Now,
                Status = ProjetoPIM4Web.Models.CallStatus.Pendente, // Status inicial: Pendente
                // Título: Usa as primeiras 50 letras da descrição
                Title = "Chamado Rápido - " + description.Substring(0, Math.Min(description.Length, 50)),
                Priority = "Baixa" // Prioridade padrão
            };

            // 4. Tenta obter o primeiro ProductServiceId disponível
            var defaultProductService = await _context.Products.FirstOrDefaultAsync();
            call.ProductServiceId = defaultProductService?.Id ?? 1; // Usa o primeiro ID ou 1 como fallback

            // 5. Salva no banco de dados
            _context.Add(call);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Chamado aberto com sucesso! Acompanhe o status na seção 'Gerenciamento de Chamados'.";
            return RedirectToAction(nameof(Index));
        }
    }

    // Modelo simples para a comunicação via chat
    public class ChatMessageModel
    {
        public string Message { get; set; }
    }

    public class CreateCallModel
    {
        public string Description { get; set; }
    }
}


