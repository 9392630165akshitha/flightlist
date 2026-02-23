using System.Linq;
using Microsoft.AspNetCore.Mvc;
using FlightList.Models;

namespace FlightList.Controllers
{
    public class FlightController : Controller
    {
        private FlightContext context { get; set; }

        public FlightController(FlightContext ctx)
        {
            context = ctx;
        }

        [HttpGet]
        public IActionResult Add()
        {
            ViewBag.Action = "Add";
            ViewBag.SourceCities = context.SourceCities.OrderBy(g => g.FromCity).ToList();
            ViewBag.DestinationCities = context.DestinationCities.OrderBy(g => g.ToCity).ToList();
            return View("Edit", new Flight());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Action = "Edit";
            ViewBag.SourceCities = context.SourceCities.OrderBy(g => g.FromCity).ToList();
            ViewBag.DestinationCities = context.DestinationCities.OrderBy(g => g.ToCity).ToList();
            var movie = context.Flights.Find(id);
            return View(movie);
        }

        [HttpPost]
        public IActionResult Edit(Flight movie)
        {
            if (ModelState.IsValid)
            {
                if (movie.FlightId == 0) 
                    context.Flights.Add(movie);
                else 
                    context.Flights.Update(movie);
                context.SaveChanges();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Action = (movie.FlightId == 0) ? "Add": "Edit";
                ViewBag.SourceCities = context.SourceCities.OrderBy(g => g.FromCity).ToList();
                ViewBag.DestinationCities = context.DestinationCities.OrderBy(g => g.ToCity).ToList();
                return View(movie);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = context.Flights.Find(id);
            return View(movie);
        }

        [HttpPost]
        public IActionResult Delete(Flight movie)
        {
            context.Flights.Remove(movie);
            context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
    }
}