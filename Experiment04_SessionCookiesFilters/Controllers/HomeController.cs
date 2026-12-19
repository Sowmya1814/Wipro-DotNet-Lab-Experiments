using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Experiment04_SessionCookiesFilters.Models;

namespace Experiment04_SessionCookiesFilters.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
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

    public IActionResult TestException()
    {
        throw new InvalidOperationException(
            "This is a test exception for MVC Exception Filter.");
    }
}
