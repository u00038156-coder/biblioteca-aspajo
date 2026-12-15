using Biblioteca.web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.web.Controllers
{
    public class BibliotecaController : Controller
    {
        private readonly BibliotecaService _service;

        public BibliotecaController(BibliotecaService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index(string? buscar)
        {
            ViewBag.Buscar = buscar;
            ViewBag.Libros = _service.BuscarLibros(buscar ?? string.Empty);
            ViewBag.Usuarios = _service.ObtenerTodosLosUsuarios();
            ViewBag.PrestamosActivos = _service.ObtenerPrestamosActivos();
            return View();
        }

        [HttpPost]
        public IActionResult RegistrarLibro(string titulo, string autor, string isbn, int anioPublicacion, int stockInicial)
        {
            try
            {
                _service.RegistrarLibro(titulo, autor, isbn, anioPublicacion, stockInicial);
                TempData["Mensaje"] = "Libro registrado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult RegistrarUsuario(string nombreCompleto, string documentoIdentidad, string correo)
        {
            try
            {
                _service.RegistrarUsuario(nombreCompleto, documentoIdentidad, correo);
                TempData["Mensaje"] = "Usuario registrado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult RegistrarPrestamo(int libroId, int usuarioId, int diasPrestamo = 7)
        {
            try
            {
                _service.RegistrarPrestamo(libroId, usuarioId, diasPrestamo);
                TempData["Mensaje"] = "Préstamo registrado y stock actualizado.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DevolverPrestamo(int prestamoId)
        {
            try
            {
                _service.RegistrarDevolucion(prestamoId);
                TempData["Mensaje"] = "Devolución registrada y stock restaurado.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
