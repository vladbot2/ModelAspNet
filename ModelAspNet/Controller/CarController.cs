using Microsoft.AspNetCore.Mvc;
using ModelAspNet.Models;

namespace WebApplication3.Controllers
{
    public class CarController : Controller
    {
        private static List<Car> cars = new List<Car>
        {
            new Car { Id = 1, Model = "BMW X5", Color = "Black", Year = 2020, BodyType = "SUV" },
            new Car { Id = 2, Model = "Audi A4", Color = "White", Year = 2018, BodyType = "Sedan" },
            new Car { Id = 3, Model = "Toyota Corolla", Color = "Red", Year = 2022, BodyType = "Sedan" }
        };

        public IActionResult Index()
        {
            return View(cars);
        }

        public IActionResult Details(int id)
        {
            var car = cars.FirstOrDefault(c => c.Id == id);
            if (car == null) return NotFound();
            return View(car);
        }

        public IActionResult Delete(int id)
        {
            var car = cars.FirstOrDefault(c => c.Id == id);
            if (car == null) return NotFound();

            cars.Remove(car);
            return RedirectToAction(nameof(Index));
        }
    }
}
