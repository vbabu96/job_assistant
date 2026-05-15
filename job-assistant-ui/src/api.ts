import type { ResumeResponse, ResumeAnalysisResponse } from './types/api';

const BASE_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5119';

export async function uploadResume(file: File): Promise<ResumeResponse> {
  const form = new FormData();
  form.append('file', file);
  const res = await fetch(`${BASE_URL}/resume`, {
    method: 'POST',
    body: form,
  });
  if (!res.ok) {
    const err = await res.json().catch(() => null);
    throw new Error(err?.error ?? 'Failed to upload resume');
  }
  return res.json();
}

export async function analyzeResume(resumeId: number): Promise<ResumeAnalysisResponse> {
  const res = await fetch(`${BASE_URL}/resume/${resumeId}/analyze`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: '{}',
  });
  if (!res.ok) throw new Error('Failed to analyze resume');
  return res.json();
}
