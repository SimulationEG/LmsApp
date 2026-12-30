namespace LmsApp.Entities;

// Surrogate key: Id is its own primary key.
// StudentId + CourseId are foreign keys, not the key of this table.
public class Enrollment
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public Student Student { get; set; } = null!;

    public int CourseId { get; set; }

    public Course Course { get; set; } = null!;
}
