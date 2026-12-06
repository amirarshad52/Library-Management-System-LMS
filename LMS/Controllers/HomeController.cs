using LMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using DAL.DB;

namespace LMS.Controllers
{
    public class HomeController : Controller
    {
        private readonly LmsDbContext _context;

        public HomeController(LmsDbContext context)
        {
            _context = context;
        }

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
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}