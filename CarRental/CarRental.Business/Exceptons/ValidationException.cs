namespace CarRental.Business.Exceptons;

public class ValidationException:Exception
{
    public ValidationException(string message):base(message)
    {
        
    }
}
