using CarsManagement.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CarsManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CarsController : ControllerBase
{

    private readonly ICarService carService;

    public CarsController(ICarService carService)
    {
        this.carService = carService;
    }

    [HttpPost]
    public IActionResult AddCar(Models.Cars car)
    {
        carService.AddCar(car);
        return Ok();
    }

    [HttpGet]
    public IActionResult GetAllCars()
    {
        var cars = carService.GetAllCars();
        return Ok(cars);
    }

    [HttpGet("{id}")]
    public IActionResult GetCarById(int id)
    {
        var car = carService.GetCarById(id);
        if (car == null)
        {
            return NotFound();
        }
        return Ok(car);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteCarById(int id)
    {
        carService.DeleteCarById(id);
        return Ok();
    }

    [HttpPut]
    public IActionResult UpdateCar(Models.Cars car)
    {
        carService.UpdateCar(car);
        return Ok();
    }
}
