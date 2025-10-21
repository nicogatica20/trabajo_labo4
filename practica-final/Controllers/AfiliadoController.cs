using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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
    public class AfiliadoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AfiliadoController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Afiliado
        [AllowAnonymous]
        public IActionResult Index(string searchApellido, string searchDni, int? page)
        {
            var query = _context.Afiliados.AsQueryable();

            if (!string.IsNullOrEmpty(searchApellido))
            {
                query = query.Where(a => a.Apellido.Contains(searchApellido));
            }

            if (!string.IsNullOrEmpty(searchDni))
            {
                query = query.Where(a => a.DNI.ToString().Contains(searchDni));
            }

            int pageSize = 5; 
            int pageNumber = page ?? 1;

            var afiliados = query
                .OrderBy(a => a.Apellido)
                .ToPagedList(pageNumber, pageSize);

            return View(afiliados);
        }

        // GET: Afiliado/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var afiliado = await _context.Afiliados
                .FirstOrDefaultAsync(m => m.Id == id);
            if (afiliado == null)
            {
                return NotFound();
            }

            return View(afiliado);
        }

        // GET: Afiliado/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Afiliado/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Apellido,Nombre,DNI,fechaNacimiento,Foto")] Afiliado afiliado, IFormFile imagen)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errores = string.Join(" | ", ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage));
                    ModelState.AddModelError("", "Errores: " + errores);
                    return View(afiliado);
                }

                // Manejo de imagen
                if (imagen != null && imagen.Length > 0)
                {
                    var rutaDestino = Path.Combine(_env.WebRootPath, "Fotografia");
                    Directory.CreateDirectory(rutaDestino);

                    var extArch = Path.GetExtension(imagen.FileName);
                    var archivoDestino = Guid.NewGuid().ToString("N") + extArch;
                    var rutaCompleta = Path.Combine(rutaDestino, archivoDestino);

                    using (var filestream = new FileStream(rutaCompleta, FileMode.Create))
                    {
                        await imagen.CopyToAsync(filestream);
                    }

                    afiliado.Foto = archivoDestino;
                }
                else
                {
                    afiliado.Foto ??= "default-user.png"; // Si no sube imagen, usa una por defecto
                }

                _context.Add(afiliado);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "Afiliado creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar el afiliado: " + ex.Message);
                return View(afiliado);
            }
        }

        // GET: Afiliado/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var afiliado = await _context.Afiliados.FindAsync(id);
            if (afiliado == null)
            {
                return NotFound();
            }
            return View(afiliado);
        }

        // POST: Afiliado/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Apellido,Nombre,DNI,fechaNacimiento,Foto")] Afiliado afiliado, IFormFile imagen)
        {
            if (id != afiliado.Id)
            {
                return NotFound();
            }

            // No validar todavía, primero resolvemos la imagen
            var afiliadoExistente = await _context.Afiliados.FindAsync(id);
            if (afiliadoExistente == null)
            {
                return NotFound();
            }

            // Actualizamos los datos principales
            afiliadoExistente.Apellido = afiliado.Apellido;
            afiliadoExistente.Nombre = afiliado.Nombre;
            afiliadoExistente.DNI = afiliado.DNI;
            afiliadoExistente.fechaNacimiento = afiliado.fechaNacimiento;

            // Procesar imagen si el usuario cargó una nueva
            if (imagen != null && imagen.Length > 0)
            {
                var rutaDestino = Path.Combine(_env.WebRootPath, "Fotografia");
                Directory.CreateDirectory(rutaDestino);

                var extArch = Path.GetExtension(imagen.FileName);
                var nuevoNombre = Guid.NewGuid().ToString("N") + extArch;
                var rutaCompleta = Path.Combine(rutaDestino, nuevoNombre);

                using (var filestream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await imagen.CopyToAsync(filestream);
                }

                // Borrar la anterior si existía
                if (!string.IsNullOrEmpty(afiliadoExistente.Foto))
                {
                    var rutaAnterior = Path.Combine(rutaDestino, afiliadoExistente.Foto);
                    if (System.IO.File.Exists(rutaAnterior))
                    {
                        System.IO.File.Delete(rutaAnterior);
                    }
                }

                afiliadoExistente.Foto = nuevoNombre;
            }
            else
            {
                // ⚠️ Si no se cargó una nueva imagen, conservar la existente
                afiliado.Foto = afiliadoExistente.Foto;
            }

            try
            {
                _context.Update(afiliadoExistente);
                await _context.SaveChangesAsync();

                TempData["Mensaje"] = "Afiliado actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Afiliados.Any(e => e.Id == afiliado.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }

        // GET: Afiliado/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var afiliado = await _context.Afiliados
                .FirstOrDefaultAsync(m => m.Id == id);
            if (afiliado == null)
            {
                return NotFound();
            }

            return View(afiliado);
        }

        // POST: Afiliado/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var afiliado = await _context.Afiliados.FindAsync(id);
            if (afiliado != null)
            {
                _context.Afiliados.Remove(afiliado);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AfiliadoExists(int id)
        {
            return _context.Afiliados.Any(e => e.Id == id);
        }
    }
}
