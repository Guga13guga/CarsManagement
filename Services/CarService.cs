using CarsManagement.Interfaces;

namespace CarsManagement.Services;

public class CarService: ICarService
{
    private readonly Database.CarsDbContext _dbContext;

    public CarService(Database.CarsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void AddCar(Models.Cars car)
    {
        _dbContext.Cars.Add(car);
        _dbContext.SaveChanges();
    }

    public IEnumerable<Models.Cars> GetAllCars()
    {
        return _dbContext.Cars.ToList();
    }

    public Models.Cars? GetCarById(int id)
    {
        return _dbContext.Cars.Find(id);
    }

    public void UpdateCar(Models.Cars car)
    {
        _dbContext.Cars.Update(car);
        _dbContext.SaveChanges();
    }

    public void DeleteCar(int id)
    {
        var car = _dbContext.Cars.Find(id);
        if (car != null)
        {
            _dbContext.Cars.Remove(car);
            _dbContext.SaveChanges();
        }
    }

    public void DeleteAllCars()
    {
        var allCars = _dbContext.Cars.ToList();
        _dbContext.Cars.RemoveRange(allCars);
        _dbContext.SaveChanges();
    }

    public void DeleteCarById(int id)
    {
        var car = _dbContext.Cars.Find(id);
        if (car != null)
        {
            _dbContext.Cars.Remove(car);
            _dbContext.SaveChanges();
        }
    }
}
