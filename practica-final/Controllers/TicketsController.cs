using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using practica_final.Data;
using practica_final.Models;
using SpreadsheetLight;
using X.PagedList;
using X.PagedList.Extensions;

namespace practica_final.Controllers
{
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        public TicketsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Tickets
        [AllowAnonymous]
        public IActionResult Index(string searchApellido, DateTime? searchFecha, int? page)
        {
            var query = _context.Tickets
                .Include(t => t.afiliado)
                .AsQueryable();

            
            if (!string.IsNullOrEmpty(searchApellido))
            {
                query = query.Where(t => t.afiliado.Apellido.Contains(searchApellido));
            }

           
            if (searchFecha.HasValue)
            {
                query = query.Where(t => t.FechaSolicitud.Date == searchFecha.Value.Date);
            }
            int pageSize = 5; 
            int pageNumber = page ?? 1; 

           
            var tickets =  query
                .OrderByDescending(t => t.FechaSolicitud)
                .ToPagedList(pageNumber, pageSize);

            return View(tickets);
        }
        [HttpPost]
        public async Task<IActionResult> ImportarExcel()
        {
            try
            {
                var archivos = HttpContext.Request.Form.Files;
                if (archivos == null || archivos.Count == 0)
                {
                    TempData["Error"] = "Debe seleccionar un archivo Excel.";
                    return RedirectToAction(nameof(Index));
                }

                var archivo = archivos[0];
                if (archivo.Length == 0)
                {
                    TempData["Error"] = "El archivo seleccionado está vacío.";
                    return RedirectToAction(nameof(Index));
                }

                var extArch = Path.GetExtension(archivo.FileName).ToLower();
                if (extArch != ".xlsx" && extArch != ".xls")
                {
                    TempData["Error"] = "Solo se permiten archivos .xlsx o .xls.";
                    return RedirectToAction(nameof(Index));
                }

                var rutaDestino = Path.Combine(_env.WebRootPath, "importaciones");
                if (!Directory.Exists(rutaDestino))
                {
                    Directory.CreateDirectory(rutaDestino);
                }

                var archivoDestino = Guid.NewGuid().ToString("N") + extArch;
                var rutaCompleta = Path.Combine(rutaDestino, archivoDestino);

                using (var filestream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(filestream);
                }

                SLDocument archXls = new SLDocument(rutaCompleta);
                List<Ticket> listaTickets = new List<Ticket>();
                int fila = 2; 

                while (!string.IsNullOrEmpty(archXls.GetCellValueAsString(fila, 1)))
                {
                    int afiliadoId = archXls.GetCellValueAsInt32(fila, 1);
                    DateTime fechaSolicitud = archXls.GetCellValueAsDateTime(fila, 2);
                    string observacion = archXls.GetCellValueAsString(fila, 3);

                    
                    bool existeAfiliado = await _context.Afiliados.AnyAsync(a => a.Id == afiliadoId);
                    if (!existeAfiliado)
                    {
                        fila++;
                        continue; 
                    }

                    listaTickets.Add(new Ticket
                    {
                        AfiliadoId = afiliadoId,
                        FechaSolicitud = fechaSolicitud,
                        Observacion = observacion
                    });

                    fila++;
                }

                if (listaTickets.Count > 0)
                {
                    _context.Tickets.AddRange(listaTickets);
                    await _context.SaveChangesAsync();
                    TempData["Mensaje"] = $"Se importaron {listaTickets.Count} tickets correctamente.";
                }
                else
                {
                    TempData["Error"] = "No se encontraron registros válidos o los afiliados no existen.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al importar el archivo: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
        // GET: Tickets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.Tickets
                .Include(t => t.afiliado)
                .Include(t => t.Detalles).ThenInclude(d => d.estado)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        // GET: Tickets/Create
        [Authorize]
        public IActionResult Create()
        {
            ViewData["AfiliadoId"] = new SelectList(_context.Afiliados, "Id", "Id");
            return View();
        }

        // POST: Tickets/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,AfiliadoId,FechaSolicitud,Observacion")] Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ticket);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Ticket creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["AfiliadoId"] = new SelectList(_context.Afiliados, "Id", "Id", ticket.AfiliadoId);
            return View(ticket);
        }

        // GET: Tickets/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            ViewData["AfiliadoId"] = new SelectList(_context.Afiliados, "Id", "Id", ticket.AfiliadoId);
            return View(ticket);
        }

        // POST: Tickets/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,AfiliadoId,fechaSolicitud,Observacion")] Ticket ticket)
        {
            if (id != ticket.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ticket);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TicketExists(ticket.Id))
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
            ViewData["AfiliadoId"] = new SelectList(_context.Afiliados, "Id", "Id", ticket.AfiliadoId);
            return View(ticket);
        }

        // GET: Tickets/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticket = await _context.Tickets
                .Include(t => t.afiliado)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        // POST: Tickets/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket != null)
            {
                _context.Tickets.Remove(ticket);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TicketExists(int id)
        {
            return _context.Tickets.Any(e => e.Id == id);
        }
    }
}
