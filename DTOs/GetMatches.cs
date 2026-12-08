namespace Exam.DTOs;

class GetMatches
{
    public int Id { get; set; }
    public int HomeTeamId { get; set; }
    public int AwayTeamId { get; set; }
    public int HomeGoals { get; set; }
    public int AwayGoals { get; set; }
    public DateOnly MatchDate { get; set; }
    public string Staduim { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public string HomeTeamName { get; set; } = null!;
    public string AwayTeamName { get; set; } = null!;
}