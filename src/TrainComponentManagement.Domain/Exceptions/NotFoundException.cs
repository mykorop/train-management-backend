namespace TrainComponentManagement.Domain.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string resourceType, int id) 
        : base($"{resourceType} with ID {id} was not found")
    {
    }
}


