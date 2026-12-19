using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EstudosMVC.Models;

namespace EstudosMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        string message = "Hello, World!";
        ViewBag.Message = message;
        string name = "Bruno";
        string profissao = "Desenvolvedor";
        string stack = "C#";
        
        ViewBag.Name = name;
        ViewBag.Profissao = profissao;
        ViewBag.Stack = stack;

        return View();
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
