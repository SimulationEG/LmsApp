namespace LmsApp.Entities;

// No Id. Not referenced by any entity yet.
// If a property of this type is added before ComplexProperty or OwnsOne,
// EF Core treats it as an entity and asks for a primary key.
public class Address
{
    public required string City { get; set; }

    public required string Street { get; set; }

    public required string ZipCode { get; set; }
}
