using System.Diagnostics;
using AdsBoard.Models;
using Microsoft.AspNetCore.Mvc;

namespace AdsBoard.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Contacts() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
