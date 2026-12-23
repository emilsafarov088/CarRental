using CarRental.Business.DTOs.Car;

namespace CarRental.Business.Interfaces;

public interface ICarSevice
{
    List<GetCarDto> GetCars(int page,int size);
    void Add(CreatCarDTO car);
    void Update(UpdateCarDto car);
    void Delete(int id);
    GetCarDto GetByBrand(string brand);
}
