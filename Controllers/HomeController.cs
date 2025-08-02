using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using formulario.Models;

namespace formulario.Controllers;



public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult RegistrarJugador(JugadorViewModel jugador)
    {
        // Mensaje personalizado de agradecimiento
        ViewData["mensaje"] = $"Gracias {jugador.Nombre} por haberte registrado a nuestro juego de LOL.";
        return View("Index");
    }
}
