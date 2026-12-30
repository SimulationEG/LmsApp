namespace LmsApp.Entities;

public class Course
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public decimal Price { get; set; }

    public int AvailableSeats { get; set; } = 5;

    public int DepartmentId { get; set; }

    public Department Department { get; set; } = null!;

    public ICollection<Enrollment> Enrollments { get; set; } = [];
}
