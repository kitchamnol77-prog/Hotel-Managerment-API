namespace HotelApi.Exceptions;

// Thrown by the Service layer when a business rule or validation fails. Becomes 400.
public class BadRequestException : Exception
{
    public BadRequestException(string message) : base(message)
    {
    }
}
