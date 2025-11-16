using TrainComponentManagement.Domain.Exceptions;

namespace TrainComponentManagement.Domain.Entities;

public class Component
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public string UniqueNumber { get; private set; }
    public bool CanAssignQuantity { get; private set; }
    public int? Quantity { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Component() { }

    public Component(string name, string uniqueNumber, bool canAssignQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Component name cannot be empty");

        if (string.IsNullOrWhiteSpace(uniqueNumber))
            throw new DomainException("Unique number cannot be empty");

        if (name.Length > 200)
            throw new DomainException("Component name cannot exceed 200 characters");

        if (uniqueNumber.Length > 50)
            throw new DomainException("Unique number cannot exceed 50 characters");

        Name = name.Trim();
        UniqueNumber = uniqueNumber.Trim().ToUpper();
        CanAssignQuantity = canAssignQuantity;
        Quantity = null;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void AssignQuantity(int quantity)
    {
        if (!CanAssignQuantity)
        {
            throw new DomainException(
                $"Component '{Name}' does not support quantity assignment");
        }

        if (quantity <= 0)
        {
            throw new DomainException(
                "Quantity must be a positive integer");
        }

        Quantity = quantity;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Component name cannot be empty");

        if (name.Length > 200)
            throw new DomainException("Component name cannot exceed 200 characters");

        Name = name.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateUniqueNumber(string uniqueNumber)
    {
        if (string.IsNullOrWhiteSpace(uniqueNumber))
            throw new DomainException("Unique number cannot be empty");

        if (uniqueNumber.Length > 50)
            throw new DomainException("Unique number cannot exceed 50 characters");

        UniqueNumber = uniqueNumber.Trim().ToUpper();
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateCanAssignQuantity(bool canAssignQuantity)
    {
        if (CanAssignQuantity && !canAssignQuantity && Quantity.HasValue)
        {
            Quantity = null;
        }

        CanAssignQuantity = canAssignQuantity;
        UpdatedAt = DateTime.UtcNow;
    }
}


