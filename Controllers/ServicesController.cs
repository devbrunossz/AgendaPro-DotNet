using AgendamentoServicos.Data;
using AgendamentoServicos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendamentoServicos.Controllers;

public class ServicesController : Controller
{
    private readonly AppDbContext _db;
    public ServicesController(AppDbContext db) => _db = db;
    public async Task<IActionResult> Index() => View(await _db.Services.OrderBy(s => s.Name).ToListAsync());
    public IActionResult Create() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Service service)
    {
        if (!ModelState.IsValid) return View(service);
        _db.Services.Add(service); await _db.SaveChangesAsync(); TempData["Success"] = "Serviço cadastrado com sucesso."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id) { var service = await _db.Services.FindAsync(id); return service == null ? NotFound() : View(service); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Service service)
    {
        if (id != service.Id) return NotFound(); if (!ModelState.IsValid) return View(service);
        _db.Update(service); await _db.SaveChangesAsync(); TempData["Success"] = "Serviço atualizado."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id) { var service = await _db.Services.FindAsync(id); return service == null ? NotFound() : View(service); }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var service = await _db.Services.FindAsync(id); if (service == null) return NotFound();
        if (await _db.Appointments.AnyAsync(a => a.ServiceId == id)) { TempData["Error"] = "Não é possível excluir um serviço que possui agendamentos."; return RedirectToAction(nameof(Index)); }
        _db.Services.Remove(service); await _db.SaveChangesAsync(); TempData["Success"] = "Serviço removido."; return RedirectToAction(nameof(Index));
    }
}
