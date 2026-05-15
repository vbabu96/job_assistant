using JobAssistantApi.Data.Entities;

namespace JobAssistantApi.Models.Responses;

public record ResumeAnalysisResponse(
    int Id,
    int ResumeId,
    List<string> Strengths,
    List<string> Weaknesses,
    List<string> Suggestions,
    List<RewrittenSection> RewrittenSections,
    double OverallScore,
    DateTime CreatedAt
);
