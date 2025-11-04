using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetoPIM4.Models;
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
            ViewData["ProductServiceId"] = new SelectList(_context.ProductServices, "Id", "Name");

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

        // POST: CallRequest/Create
        // Cria um novo chamado no banco de dados
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Description,ProductServiceId,Priority")] Call call)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return NotFound($"Não foi possível carregar o usuário com ID '{_userManager.GetUserId(User)}'.");
                }

                call.UserId = user.Id;
                call.OpenedDate = System.DateTime.Now;
                call.Status = CallStatus.Pendente; // Status inicial

                _context.Add(call);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Chamado aberto com sucesso! Acompanhe o status na seção 'Gerenciamento de Chamados'.";
                return RedirectToAction(nameof(Index));
            }

            // Se o modelo não for válido, recarrega a view com os dados
            ViewData["ProductServiceId"] = new SelectList(_context.ProductServices, "Id", "Name", call.ProductServiceId);
            return View("Index", call);
        }
    }

    // Modelo simples para a comunicação via chat
    public class ChatMessageModel
    {
        public string Message { get; set; }
    }
}


