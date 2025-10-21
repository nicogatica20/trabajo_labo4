using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using practica_final.Data;
using practica_final.Models;

namespace practica_final.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var ticketsPendientes = await _context.Tickets
            .Include(t => t.afiliado)
            .Include(t => t.Detalles).ThenInclude(d => d.estado)
            .Where(t => t.Detalles.Any(d => d.estado.Descripcion == "Pendiente"))
            .OrderBy(t => t.FechaSolicitud)
            .ToListAsync();

        return View(ticketsPendientes);
    }


    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
