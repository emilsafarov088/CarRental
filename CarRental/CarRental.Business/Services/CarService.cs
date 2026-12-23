using CarRental.Business.DTOs.Car;
using CarRental.Business.Interfaces;
using CarRental.Business.Exceptons;
using CarRental.Core.Entities;

namespace CarRental.Business.Services;

public class CarService : ICarSevice
{
    public void Add(CreatCarDTO car)
    {
        if (car.Brand.Trim() is null)
        {
            throw new ValidationException("Brand is required");
        }

        if(car.Model.Trim() is null)
        {
            throw new ValidationException("Model is required");
        }

        Car new_car = new()
        {
            Brand = car.Brand,
            Model = car.Model,
            Year = car.Year,
            DailyPrice = car.DailyPrice,
            Fuel = car.Fuel,
        };
        
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public GetCarDto GetByBrand(string brand)
    {
        throw new NotImplementedException();
    }

    public List<GetCarDto> GetCars(int page, int size)
    {
        throw new NotImplementedException();
    }

    public void Update(UpdateCarDto car)
    {
        throw new NotImplementedException();
    }
}
