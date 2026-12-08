namespace Exam.Entities;

public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string City { get; set; } = null!;
    public int FoundedYear { get; set; }
    public string Coach { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}