namespace JobAssistantApi.Data.Entities;

public class Resume
{
    public int Id { get; set; }
    public required string FileName { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ResumeAnalysis> Analyses { get; set; } = [];
}
