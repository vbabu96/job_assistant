namespace JobAssistantApi.Data.Entities;

public class ResumeAnalysis
{
    public int Id { get; set; }
    public int ResumeId { get; set; }
    public Resume Resume { get; set; } = null!;
    public List<string> Strengths { get; set; } = [];
    public List<string> Weaknesses { get; set; } = [];
    public List<string> Suggestions { get; set; } = [];
    public double OverallScore { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
