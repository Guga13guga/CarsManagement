namespace CarsManagement.Interfaces;

public interface ICarService
{
    void AddCar(Models.Cars car);

    IEnumerable<Models.Cars> GetAllCars();

    Models.Cars? GetCarById(int id);

    void UpdateCar(Models.Cars car);

    void DeleteCar(int id);

    void DeleteAllCars();

    void DeleteCarById(int id);
}
