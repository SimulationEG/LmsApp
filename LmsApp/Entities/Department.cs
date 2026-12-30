namespace LmsApp.Entities;

public class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public ICollection<Course> Courses { get; set; } = [];
}
