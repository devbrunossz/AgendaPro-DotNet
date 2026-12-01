using AgendamentoServicos.Data;
using AgendamentoServicos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendamentoServicos.Controllers;

public class UsersController : Controller
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) => _db = db;
    public async Task<IActionResult> Index() => View(await _db.Users.OrderBy(u => u.Name).ToListAsync());
    public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(User user)
    {
        if (await _db.Users.AnyAsync(u => u.Email == user.Email)) ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
        if (!ModelState.IsValid) return View(user);
        _db.Users.Add(user); await _db.SaveChangesAsync(); TempData["Success"] = "Usuário cadastrado com sucesso."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id) { var user = await _db.Users.FindAsync(id); return user == null ? NotFound() : View(user); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, User user)
    {
        if (id != user.Id) return NotFound();
        if (await _db.Users.AnyAsync(u => u.Email == user.Email && u.Id != id)) ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
        if (!ModelState.IsValid) return View(user);
        _db.Update(user); await _db.SaveChangesAsync(); TempData["Success"] = "Cadastro atualizado."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id) { var user = await _db.Users.FindAsync(id); return user == null ? NotFound() : View(user); }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var user = await _db.Users.FindAsync(id); if (user == null) return NotFound();
        if (await _db.Appointments.AnyAsync(a => a.UserId == id)) { TempData["Error"] = "Não é possível excluir um usuário que possui agendamentos."; return RedirectToAction(nameof(Index)); }
        _db.Users.Remove(user); await _db.SaveChangesAsync(); TempData["Success"] = "Usuário removido."; return RedirectToAction(nameof(Index));
    }
}
