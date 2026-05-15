import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { vi } from 'vitest';
import App from '../App';
import * as api from '../api';

vi.mock('../api');

const mockUploadResume = vi.mocked(api.uploadResume);
const mockAnalyzeResume = vi.mocked(api.analyzeResume);

const MOCK_RESUME = { id: 1, fileName: 'resume.docx', createdAt: '2026-01-01T00:00:00Z' };
const MOCK_ANALYSIS = {
  id: 1,
  resumeId: 1,
  strengths: ['Strong communication'],
  weaknesses: ['Lacks leadership examples'],
  suggestions: ['Add quantified achievements'],
  overallScore: 7,
  createdAt: '2026-01-01T00:00:00Z',
};

function makeFile(name = 'resume.docx') {
  return new File(['content'], name, { type: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document' });
}

beforeEach(() => vi.clearAllMocks());

describe('Upload step', () => {
  it('renders file input and disabled upload button', () => {
    render(<App />);
    expect(screen.getByLabelText(/resume file/i)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /upload/i })).toBeDisabled();
  });

  it('enables upload button once a file is selected', async () => {
    render(<App />);
    await userEvent.upload(screen.getByLabelText(/resume file/i), makeFile());
    expect(screen.getByRole('button', { name: /upload/i })).toBeEnabled();
  });

  it('shows file name and size after selecting a file', async () => {
    render(<App />);
    await userEvent.upload(screen.getByLabelText(/resume file/i), makeFile('my-cv.docx'));
    expect(screen.getByText(/my-cv\.docx/)).toBeInTheDocument();
  });
});

describe('After successful upload', () => {
  it('shows analyze button and disables file input', async () => {
    mockUploadResume.mockResolvedValueOnce(MOCK_RESUME);
    render(<App />);

    await userEvent.upload(screen.getByLabelText(/resume file/i), makeFile());
    await userEvent.click(screen.getByRole('button', { name: /upload/i }));

    await waitFor(() => expect(screen.getByRole('button', { name: /analyze/i })).toBeInTheDocument());
    expect(screen.getByLabelText(/resume file/i)).toBeDisabled();
  });

  it('shows uploaded file name in green confirmation', async () => {
    mockUploadResume.mockResolvedValueOnce(MOCK_RESUME);
    render(<App />);

    await userEvent.upload(screen.getByLabelText(/resume file/i), makeFile());
    await userEvent.click(screen.getByRole('button', { name: /upload/i }));

    await waitFor(() => expect(screen.getByText(/uploaded successfully/i)).toBeInTheDocument());
  });
});

describe('Analyze step', () => {
  it('shows results after successful analysis', async () => {
    mockUploadResume.mockResolvedValueOnce(MOCK_RESUME);
    mockAnalyzeResume.mockResolvedValueOnce(MOCK_ANALYSIS);
    render(<App />);

    await userEvent.upload(screen.getByLabelText(/resume file/i), makeFile());
    await userEvent.click(screen.getByRole('button', { name: /upload/i }));
    await waitFor(() => screen.getByRole('button', { name: /analyze/i }));
    await userEvent.click(screen.getByRole('button', { name: /analyze/i }));

    await waitFor(() => expect(screen.getByText('Strong communication')).toBeInTheDocument());
    expect(screen.getByText('Lacks leadership examples')).toBeInTheDocument();
    expect(screen.getByText('Add quantified achievements')).toBeInTheDocument();
  });

  it('shows error and keeps analyze button when analysis fails', async () => {
    mockUploadResume.mockResolvedValueOnce(MOCK_RESUME);
    mockAnalyzeResume.mockRejectedValueOnce(new Error('OpenAI timeout'));
    render(<App />);

    await userEvent.upload(screen.getByLabelText(/resume file/i), makeFile());
    await userEvent.click(screen.getByRole('button', { name: /upload/i }));
    await waitFor(() => screen.getByRole('button', { name: /analyze/i }));
    await userEvent.click(screen.getByRole('button', { name: /analyze/i }));

    await waitFor(() => expect(screen.getByText(/try again/i)).toBeInTheDocument());
    expect(screen.getByRole('button', { name: /analyze/i })).toBeInTheDocument();
  });
});

describe('Start over', () => {
  it('resets to upload screen', async () => {
    mockUploadResume.mockResolvedValueOnce(MOCK_RESUME);
    mockAnalyzeResume.mockResolvedValueOnce(MOCK_ANALYSIS);
    render(<App />);

    await userEvent.upload(screen.getByLabelText(/resume file/i), makeFile());
    await userEvent.click(screen.getByRole('button', { name: /upload/i }));
    await waitFor(() => screen.getByRole('button', { name: /analyze/i }));
    await userEvent.click(screen.getByRole('button', { name: /analyze/i }));
    await waitFor(() => screen.getByRole('button', { name: /start over/i }));
    await userEvent.click(screen.getByRole('button', { name: /start over/i }));

    expect(screen.getByLabelText(/resume file/i)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /upload/i })).toBeDisabled();
  });
});
