using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjetoPIM4.Models;
using ProjetoPIM4Web.Data;
using ProjetoPIM4Web.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ProjetoPIM4Web.Controllers
{
    [Authorize(Roles = "Administrator")] // Apenas Administradores podem gerenciar chamados
    public class CallController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<Users> _userManager;

        public CallController(AppDbContext context, UserManager<Users> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Call
        // Lista todos os chamados para o Administrador
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Calls
                .Include(c => c.ProductService)
                .Include(c => c.User)
                .OrderByDescending(c => c.OpenedDate); // Ordena pelos mais recentes

            return View(await appDbContext.ToListAsync());
        }

        // GET: Call/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var call = await _context.Calls
                .Include(c => c.ProductService)
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (call == null)
            {
                return NotFound();
            }

            return View(call);
        }

        // GET: Call/Edit/5
        // Permite ao Administrador mudar o Status e a Prioridade
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var call = await _context.Calls.FindAsync(id);
            if (call == null)
            {
                return NotFound();
            }

            // Prepara as listas para o formulário
            ViewData["ProductServiceId"] = new SelectList(_context.ProductServices, "Id", "Name", call.ProductServiceId);
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", call.UserId); // Não é necessário mudar o usuário

            return View(call);
        }

        // POST: Call/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Description,OpenedDate,Status,Priority,UserId,ProductServiceId")] Call call)
        {
            if (id != call.Id)
            {
                return NotFound();
            }

            // O Administrador só deve poder mudar Status e Prioridade
            if (ModelState.IsValid)
            {
                try
                {
                    // Garante que o Title, Description, UserId e ProductServiceId não sejam alterados
                    var existingCall = await _context.Calls.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
                    if (existingCall == null)
                    {
                        return NotFound();
                    }

                    call.Title = existingCall.Title;
                    call.Description = existingCall.Description;
                    call.UserId = existingCall.UserId;
                    call.ProductServiceId = existingCall.ProductServiceId;
                    call.OpenedDate = existingCall.OpenedDate; // Mantém a data original

                    _context.Update(call);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CallExists(call.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ProductServiceId"] = new SelectList(_context.ProductServices, "Id", "Name", call.ProductServiceId);
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Id", call.UserId);
            return View(call);
        }

        // GET: Call/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var call = await _context.Calls
                .Include(c => c.ProductService)
                .Include(c => c.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (call == null)
            {
                return NotFound();
            }

            return View(call);
        }

        // POST: Call/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var call = await _context.Calls.FindAsync(id);
            if (call != null)
            {
                _context.Calls.Remove(call);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CallExists(int id)
        {
            return _context.Calls.Any(e => e.Id == id);
        }
    }
}

