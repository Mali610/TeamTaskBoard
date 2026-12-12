import { auth } from '../lib/firebase';
import type {
  CreateProjectInput,
  OverdueReportItem,
  Project,
  TaskInput,
  TaskItem,
  TaskPriority,
  TaskStatus,
} from '../types/models';

const API_BASE_URL =
  import.meta.env.VITE_API_BASE_URL || 'http://localhost:5265';

interface ApiErrorBody {
  error?: string;
  details?: Record<string, string[]>;
}

async function apiRequest<T>(
  path: string,
  options: RequestInit = {}
): Promise<T> {
  const currentUser = auth.currentUser;
  if (!currentUser) {
    throw new Error('You must be signed in to perform this action.');
  }

  // Firebase automatically refreshes expired tokens when getIdToken() is called.
  const token = await currentUser.getIdToken();

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`,
      ...options.headers,
    },
  });

  if (response.status === 204) {
    return undefined as T;
  }

  const text = await response.text();
  const data = text ? JSON.parse(text) : null;

  if (!response.ok) {
    const body = data as ApiErrorBody | null;
    if (body?.details) {
      const firstFieldErrors = Object.values(body.details).flat();
      if (firstFieldErrors.length > 0) {
        throw new Error(firstFieldErrors[0]);
      }
    }
    throw new Error(body?.error || `Request failed (${response.status}).`);
  }

  return data as T;
}

export function fetchProjects(): Promise<Project[]> {
  return apiRequest<Project[]>('/api/projects');
}

export function createProject(input: CreateProjectInput): Promise<Project> {
  return apiRequest<Project>('/api/projects', {
    method: 'POST',
    body: JSON.stringify(input),
  });
}

export interface TaskQueryParams {
  status?: TaskStatus | '';
  priority?: TaskPriority | '';
  search?: string;
  page?: number;
  pageSize?: number;
}

export function fetchTasks(
  projectId: number,
  params: TaskQueryParams = {},
  signal?: AbortSignal
): Promise<TaskItem[]> {
  const query = new URLSearchParams();
  if (params.status) query.set('status', params.status);
  if (params.priority) query.set('priority', params.priority);
  if (params.search?.trim()) query.set('search', params.search.trim());
  if (params.page) query.set('page', String(params.page));
  if (params.pageSize) query.set('pageSize', String(params.pageSize));

  const suffix = query.toString() ? `?${query.toString()}` : '';
  return apiRequest<TaskItem[]>(`/api/projects/${projectId}/tasks${suffix}`, {
    signal,
  });
}

export function createTask(
  projectId: number,
  input: TaskInput
): Promise<TaskItem> {
  return apiRequest<TaskItem>(`/api/projects/${projectId}/tasks`, {
    method: 'POST',
    body: JSON.stringify(input),
  });
}

export function updateTask(
  taskId: number,
  input: TaskInput
): Promise<TaskItem> {
  return apiRequest<TaskItem>(`/api/tasks/${taskId}`, {
    method: 'PUT',
    body: JSON.stringify(input),
  });
}

export function deleteTask(taskId: number): Promise<void> {
  return apiRequest<void>(`/api/tasks/${taskId}`, {
    method: 'DELETE',
  });
}

export function fetchOverdueReport(): Promise<OverdueReportItem[]> {
  return apiRequest<OverdueReportItem[]>('/api/reports/overdue-by-user');
}
