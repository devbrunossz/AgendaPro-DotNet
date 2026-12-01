using AgendamentoServicos.Data;
using AgendamentoServicos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgendamentoServicos.Controllers;

public class AppointmentsController : Controller
{
    private readonly AppDbContext _db;
    public AppointmentsController(AppDbContext db) => _db = db;
    private async Task LoadOptions() {
        ViewBag.UserId = new SelectList(await _db.Users.OrderBy(u => u.Name).ToListAsync(), "Id", "Name");
        ViewBag.ServiceId = new SelectList(await _db.Services.OrderBy(s => s.Name).ToListAsync(), "Id", "Name");
        ViewBag.Statuses = new SelectList(new[] { "Agendado", "Confirmado", "Concluído", "Cancelado" });
    }
    public async Task<IActionResult> Index() => View(await _db.Appointments.Include(a => a.User).Include(a => a.Service).OrderBy(a => a.ScheduledAt).ToListAsync());
    public async Task<IActionResult> Create() { await LoadOptions(); return View(new Appointment { ScheduledAt = DateTime.Now.AddDays(1) }); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Appointment appointment)
    {
        if (appointment.ScheduledAt <= DateTime.Now) ModelState.AddModelError("ScheduledAt", "Escolha uma data e horário futuros.");
        if (!await _db.Users.AnyAsync(u => u.Id == appointment.UserId)) ModelState.AddModelError("UserId", "Selecione um cliente válido.");
        if (!await _db.Services.AnyAsync(s => s.Id == appointment.ServiceId)) ModelState.AddModelError("ServiceId", "Selecione um serviço válido.");
        bool conflict = await _db.Appointments.AnyAsync(a => a.ScheduledAt == appointment.ScheduledAt && a.Status != "Cancelado");
        if (conflict) ModelState.AddModelError("ScheduledAt", "Já existe um agendamento nesse horário.");
        if (!ModelState.IsValid) { await LoadOptions(); return View(appointment); }
        _db.Appointments.Add(appointment); await _db.SaveChangesAsync(); TempData["Success"] = "Agendamento criado com sucesso."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id) { var item = await _db.Appointments.FindAsync(id); if (item == null) return NotFound(); await LoadOptions(); return View(item); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Appointment appointment)
    {
        if (id != appointment.Id) return NotFound();
        if (appointment.ScheduledAt <= DateTime.Now) ModelState.AddModelError("ScheduledAt", "Escolha uma data e horário futuros.");
        if (await _db.Appointments.AnyAsync(a => a.Id != id && a.ScheduledAt == appointment.ScheduledAt && a.Status != "Cancelado")) ModelState.AddModelError("ScheduledAt", "Já existe um agendamento nesse horário.");
        if (!ModelState.IsValid) { await LoadOptions(); return View(appointment); }
        _db.Update(appointment); await _db.SaveChangesAsync(); TempData["Success"] = "Agendamento atualizado."; return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id) { var item = await _db.Appointments.Include(a => a.User).Include(a => a.Service).FirstOrDefaultAsync(a => a.Id == id); return item == null ? NotFound() : View(item); }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) { var item = await _db.Appointments.FindAsync(id); if (item == null) return NotFound(); _db.Appointments.Remove(item); await _db.SaveChangesAsync(); TempData["Success"] = "Agendamento removido."; return RedirectToAction(nameof(Index)); }
}
