// Mirrors the server's DTOs of the jobs overview (Shared.Infrastructure/Jobs), one to one.

export type JobGroup = 'Waiting' | 'Succeeded' | 'Failed';

export interface JobListItemDto {
  id: string;
  kind: string;
  subjectId: string;
  at: string;
  attemptCount: number;
}

export interface JobAttemptDto {
  at: string;
  error: string;
}

export interface JobDetailsDto {
  id: string;
  kind: string;
  subjectId: string;
  at: string;
  attemptCount: number;
  attempts: JobAttemptDto[];
}
