namespace JobAssistantApi.Models.Responses;

public record ResumeAnalysisResponse(
    int Id,
    int ResumeId,
    List<string> Strengths,
    List<string> Weaknesses,
    List<string> Suggestions,
    double OverallScore,
    DateTime CreatedAt
);
