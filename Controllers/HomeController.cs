using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TelevisionCatalog.Web.Data;

namespace TelevisionCatalog.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var televisionCount = await _context.Televisions.CountAsync();

        ViewBag.TelevisionCount = televisionCount;

        return View();
    }
}