export interface ResumeResponse {
  id: number;
  fileName: string;
  createdAt: string;
}

export interface RewrittenSection {
  original: string;
  rewritten: string;
  reason: string;
}

export interface ResumeAnalysisResponse {
  id: number;
  resumeId: number;
  strengths: string[];
  weaknesses: string[];
  suggestions: string[];
  rewrittenSections: RewrittenSection[];
  overallScore: number;
  createdAt: string;
}
