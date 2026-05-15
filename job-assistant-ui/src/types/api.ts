export interface ResumeResponse {
  id: number;
  fileName: string;
  createdAt: string;
}

export interface ResumeAnalysisResponse {
  id: number;
  resumeId: number;
  strengths: string[];
  weaknesses: string[];
  suggestions: string[];
  overallScore: number;
  createdAt: string;
}
