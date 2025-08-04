using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Domain;
using Infrastructure;

namespace Presentation.WebApp.Controllers
{




    public class PrestamosController : Controller
    {
        private readonly PrestamosDbContext _prestamosDbContext;
        private readonly UsuariosDbContext _usuariosDbContext;
        private readonly LibrosDbContext _librosDbContext;












        public PrestamosController(IConfiguration configuration)
        {
            var connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found.");

            _prestamosDbContext = new PrestamosDbContext(connectionString);
            _usuariosDbContext = new UsuariosDbContext(configuration.GetConnectionString("DefaultConnection")!);
            _librosDbContext = new LibrosDbContext(configuration.GetConnectionString("DefaultConnection")!);
        }







        public IActionResult Index()
        {
            var data = _prestamosDbContext.List();
            return View(data);
        }









        public IActionResult Details(Guid id)
        {
            var data = _prestamosDbContext.Details(id);
            if (data == null)
                return NotFound();

            return View(data);
        }





        public IActionResult Create()
        {
            PopulateSelectLists();
            return View();
        }









        [HttpPost]
        public IActionResult Create(IM253E09Prestamo data)
        {
            if (!ModelState.IsValid)
            {
                PopulateSelectLists(data);
                return View(data);
            }

            data.Id = Guid.NewGuid();
            data.FechaPrestamo = DateTime.Now;
            _prestamosDbContext.Create(data);

            return RedirectToAction(nameof(Index));
        }








        public IActionResult Edit(Guid id)
        {
            var data = _prestamosDbContext.Details(id);
            if (data == null)
                return NotFound();

            PopulateSelectLists(data);
            return View(data);
        }









        [HttpPost]
        public IActionResult Edit(IM253E09Prestamo data)
        {
            if (!ModelState.IsValid)
            {
                PopulateSelectLists(data);
                return View(data);
            }

            _prestamosDbContext.Edit(data);
            return RedirectToAction(nameof(Index));
        }






        public IActionResult Delete(Guid id)
        {
            _prestamosDbContext.Delete(id);
            return RedirectToAction(nameof(Index));
        }







        private void PopulateSelectLists(IM253E09Prestamo? prestamo = null)
        {
            var usuarios = _usuariosDbContext.List();
            var libros = _librosDbContext.List();

            ViewBag.UsuarioId = new SelectList(
                usuarios, "Id", "Nombre", prestamo?.UsuarioId);

            ViewBag.LibroId = new SelectList(
                libros, "Id", "Autor", prestamo?.LibroId);
        }
    }
}
