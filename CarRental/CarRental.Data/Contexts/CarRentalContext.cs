using CarRental.Core.Entities;

namespace CarRental.Data.Contexts;

public static class CarRentalContext
{
    public static List<Car> Cars { get; set; } = new List<Car>();
    public static List<Customer> Customers { get; set; } = new List<Customer>();
    public static List<Rental> Rentals { get; set; } = new List<Rental>();
}
