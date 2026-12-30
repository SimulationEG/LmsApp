namespace LmsApp.Entities;

// Logical foreign key: EntityId can be a Course or an Instructor.
// There is no navigation, and no HasForeignKey.
public class Rating
{
    public int Id { get; set; }

    public int EntityId { get; set; }

    public EntityType EntityType { get; set; }

    public int Stars { get; set; }
}
