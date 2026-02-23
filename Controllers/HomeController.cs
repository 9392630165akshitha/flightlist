using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightList.Models;

namespace FlightList.Controllers
{
    public class HomeController : Controller
    {
        private FlightContext context { get; set; }

        public HomeController(FlightContext ctx)
        {
            context = ctx;
        }

        public IActionResult Index()
        {
            var movies = context.Flights
                .Include(m => m.SourceCity)
                .Include(m => m.DestinationCity)
                .OrderBy(m => m.SourceCity)
                .ToList();
            return View(movies);
        }
    }
}