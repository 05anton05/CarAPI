using CarApi.Controllers.Model;
using Microsoft.AspNetCore.Mvc;

namespace CarApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarController : ControllerBase
    {
        private static readonly List<Car> cars = new();

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(cars);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var car = cars.FirstOrDefault(c => c.Id == id);
            return car is not null ? Ok(car) : NotFound();
        }

        [HttpPost]
        public IActionResult Create(Car car)
        {
            cars.Add(car);
            return CreatedAtAction(nameof(Get), new { id = car.Id }, car);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Car updated)
        {
            var existing = cars.FirstOrDefault(c => c.Id == id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.Brand = updated.Brand;
            existing.Year = updated.Year;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var car = cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
            {
                return NotFound();
            }

            cars.Remove(car);
            return NoContent();
        }
    }

}
