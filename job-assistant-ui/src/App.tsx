import { useState } from 'react';
import { uploadResume, analyzeResume } from './api';
import type { ResumeAnalysisResponse, RewrittenSection } from './types/api';
import './App.css';

type Step = 'upload' | 'results';

const STEP_ORDER: Step[] = ['upload', 'results'];

function isStepDone(s: Step, current: Step): boolean {
  return STEP_ORDER.indexOf(s) < STEP_ORDER.indexOf(current);
}

export default function App() {
  const [step, setStep] = useState<Step>('upload');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const [file, setFile] = useState<File | null>(null);
  const [uploadedFileName, setUploadedFileName] = useState<string | null>(null);
  const [resumeId, setResumeId] = useState<number | null>(null);
  const [analysis, setAnalysis] = useState<ResumeAnalysisResponse | null>(null);

  async function handleUpload() {
    if (!file) return;
    setError(null);
    setLoading(true);
    try {
      const resume = await uploadResume(file);
      setResumeId(resume.id);
      setUploadedFileName(resume.fileName);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to upload. Make sure the API is running on port 5119.');
    } finally {
      setLoading(false);
    }
  }

  async function handleAnalyze() {
    if (!resumeId) return;
    setError(null);
    setLoading(true);
    try {
      const result = await analyzeResume(resumeId);
      setAnalysis(result);
      setStep('results');
    } catch {
      setError('Analysis failed. You can try again without re-uploading.');
    } finally {
      setLoading(false);
    }
  }

  function handleStartOver() {
    setStep('upload');
    setFile(null);
    setUploadedFileName(null);
    setResumeId(null);
    setAnalysis(null);
    setError(null);
  }

  const scoreColor =
    !analysis ? '' :
    analysis.overallScore >= 8 ? 'score-high' :
    analysis.overallScore >= 5 ? 'score-mid' : 'score-low';

  return (
    <div className="app">
      <header className="app-header">
        <h1>Job Assistant</h1>
        <p className="subtitle">AI-powered resume analysis</p>
      </header>

      <div className="steps">
        {STEP_ORDER.map((s, i) => (
          <div
            key={s}
            className={`step-item ${step === s ? 'active' : ''} ${isStepDone(s, step) ? 'done' : ''}`}
          >
            <div className="step-circle">{isStepDone(s, step) ? '✓' : i + 1}</div>
            <span className="step-label">
              {s === 'upload' ? 'Upload' : 'Results'}
            </span>
          </div>
        ))}
      </div>

      <main className="card">
        {error && <div className="error-banner">{error}</div>}

        {step === 'upload' && (
          <div className="form-section">
            <h2>Upload Your Resume</h2>
            <p className="hint">Select a PDF or DOCX file to get started</p>

            <div className="form-group">
              <label htmlFor="resumeFile">Resume file <span className="required">*</span></label>
              <input
                id="resumeFile"
                type="file"
                accept=".pdf,.docx"
                disabled={!!resumeId}
                onChange={e => {
                  setFile(e.target.files?.[0] ?? null);
                  setResumeId(null);
                  setUploadedFileName(null);
                  setError(null);
                }}
              />
              {uploadedFileName
                ? <p className="file-info success-text">{uploadedFileName} — uploaded successfully</p>
                : file && <p className="file-info">{file.name} &mdash; {(file.size / 1024).toFixed(1)} KB</p>
              }
            </div>

            {!resumeId ? (
              <button className="btn-primary" onClick={handleUpload} disabled={loading || !file}>
                {loading ? 'Uploading...' : 'Upload →'}
              </button>
            ) : (
              <div className="btn-row">
                <button className="btn-secondary" onClick={handleStartOver}>Change File</button>
                <button className="btn-primary" onClick={handleAnalyze} disabled={loading}>
                  {loading ? 'Analyzing...' : 'Analyze →'}
                </button>
              </div>
            )}
          </div>
        )}

        {step === 'results' && analysis && (
          <div className="results-section">
            <div className="results-header">
              <h2>Analysis Results</h2>
              <div className={`score-badge ${scoreColor}`}>
                <span className="score-num">{analysis.overallScore}</span>
                <span className="score-denom">/10</span>
              </div>
            </div>

            <div className="result-block strengths">
              <h3>Strengths</h3>
              <ul>
                {analysis.strengths.map((s, i) => <li key={i}>{s}</li>)}
              </ul>
            </div>

            <div className="result-block weaknesses">
              <h3>Weaknesses</h3>
              <ul>
                {analysis.weaknesses.map((w, i) => <li key={i}>{w}</li>)}
              </ul>
            </div>

            <div className="result-block suggestions">
              <h3>Suggestions</h3>
              <ul>
                {analysis.suggestions.map((s, i) => <li key={i}>{s}</li>)}
              </ul>
            </div>

            {analysis.rewrittenSections.length > 0 && (
              <div className="result-block rewrites">
                <h3>Rewrite Suggestions</h3>
                {analysis.rewrittenSections.map((section: RewrittenSection, i: number) => (
                  <div key={i} className="rewrite-card">
                    <p className="rewrite-reason">{section.reason}</p>
                    <div className="rewrite-diff">
                      <div className="diff-block diff-original">
                        <span className="diff-label">Before</span>
                        <p>{section.original}</p>
                      </div>
                      <div className="diff-block diff-rewritten">
                        <span className="diff-label">After</span>
                        <p>{section.rewritten}</p>
                      </div>
                    </div>
                  </div>
                ))}
              </div>
            )}

            <div className="btn-row">
              <button className="btn-primary" onClick={handleStartOver}>Start Over</button>
            </div>
          </div>
        )}
      </main>
    </div>
  );
}
