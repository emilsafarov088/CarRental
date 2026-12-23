using CarRental.Core.Enums;

namespace CarRental.Business.DTOs.Car;

public class CreatCarDTO
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public decimal DailyPrice { get; set; }
    public FuelType Fuel { get; set; }
}
