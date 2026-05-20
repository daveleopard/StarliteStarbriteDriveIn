using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StarliteStarbrite.Web.Models;

namespace StarliteStarbrite.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    // These simple actions return placeholder pages for the main site navigation.
    public IActionResult NowPlaying()
    {
        return View();
    }

    public IActionResult SnackBar()
    {
        return View();
    }

    public IActionResult FirstVisit()
    {
        return View();
    }

    public IActionResult History()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
