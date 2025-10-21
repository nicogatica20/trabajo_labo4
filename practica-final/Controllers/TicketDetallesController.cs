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

namespace practica_final.Controllers
{
    public class TicketDetallesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TicketDetallesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: TicketDetalles
        [AllowAnonymous]
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 5; 

            var query = _context.TicketDetalles
                .Include(t => t.estado)
                .Include(t => t.ticket)
                .ThenInclude(t => t.afiliado)
                .OrderByDescending(t => t.fechaEstado); 

            
            int totalRegistros = await query.CountAsync();

           
            var ticketDetalles = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

           
            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalRegistros / (double)pageSize);

            return View(ticketDetalles);
        }

        // GET: TicketDetalles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticketDetalle = await _context.TicketDetalles
                .Include(t => t.estado)
                .Include(t => t.ticket)
                .ThenInclude(t => t.afiliado)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ticketDetalle == null)
            {
                return NotFound();
            }

            return View(ticketDetalle);
        }

        // GET: TicketDetalles/Create
        [Authorize]
        public IActionResult Create()
        {
            ViewData["EstadoId"] = new SelectList(_context.Estados, "Id", "Id");
            ViewData["TicketId"] = new SelectList(_context.Tickets, "Id", "Id");
            return View();
        }

        // POST: TicketDetalles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TicketId,DescripcionPedido,EstadoId,fechaEstado")] TicketDetalle ticketDetalle)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ticketDetalle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EstadoId"] = new SelectList(_context.Estados, "Id", "Id", ticketDetalle.EstadoId);
            ViewData["TicketId"] = new SelectList(_context.Tickets, "Id", "Id", ticketDetalle.TicketId);
            return View(ticketDetalle);
        }

        // GET: TicketDetalles/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticketDetalle = await _context.TicketDetalles
                .Include(t => t.ticket)
                    .ThenInclude(t => t.afiliado)
                .Include(t => t.estado)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticketDetalle == null)
            {
                return NotFound();
            }

            
            ViewData["TicketId"] = new SelectList(
                _context.Tickets.Include(t => t.afiliado)
                .Select(t => new {
                    t.Id,
                    NombreAfiliado = t.afiliado.Apellido + ", " + t.afiliado.Nombre
                }),
                "Id",
                "NombreAfiliado",
                ticketDetalle.TicketId
            );

           
            ViewData["EstadoId"] = new SelectList(
                _context.Estados,
                "Id",
                "Descripcion",
                ticketDetalle.EstadoId
            );

            return View(ticketDetalle);
        }

        // POST: TicketDetalles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TicketId,DescripcionPedido,EstadoId,fechaEstado")] TicketDetalle ticketDetalle)
        {
            if (id != ticketDetalle.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ticketDetalle);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TicketDetalleExists(ticketDetalle.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            
            ViewData["TicketId"] = new SelectList(
                _context.Tickets.Include(t => t.afiliado)
                .Select(t => new {
                    t.Id,
                    NombreAfiliado = t.afiliado.Apellido + ", " + t.afiliado.Nombre
                }),
                "Id",
                "NombreAfiliado",
                ticketDetalle.TicketId
            );

            ViewData["EstadoId"] = new SelectList(
                _context.Estados,
                "Id",
                "Descripcion",
                ticketDetalle.EstadoId
            );

            return View(ticketDetalle);
        }

        // GET: TicketDetalles/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ticketDetalle = await _context.TicketDetalles
                .Include(t => t.estado)
                .Include(t => t.ticket)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ticketDetalle == null)
            {
                return NotFound();
            }

            return View(ticketDetalle);
        }

        // POST: TicketDetalles/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ticketDetalle = await _context.TicketDetalles.FindAsync(id);
            if (ticketDetalle != null)
            {
                _context.TicketDetalles.Remove(ticketDetalle);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TicketDetalleExists(int id)
        {
            return _context.TicketDetalles.Any(e => e.Id == id);
        }
    }
}
