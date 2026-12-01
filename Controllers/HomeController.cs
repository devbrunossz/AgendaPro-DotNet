using AgendamentoServicos.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgendamentoServicos.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    public HomeController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Index()
    {
        ViewBag.Users = await _context.Users.CountAsync();
        ViewBag.Services = await _context.Services.CountAsync();
        ViewBag.Appointments = await _context.Appointments.CountAsync();
        ViewBag.NextAppointments = await _context.Appointments
            .Include(a => a.User).Include(a => a.Service)
            .Where(a => a.ScheduledAt >= DateTime.Now)
            .OrderBy(a => a.ScheduledAt).Take(5).ToListAsync();
        return View();
    }
}
