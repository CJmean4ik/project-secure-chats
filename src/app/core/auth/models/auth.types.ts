export interface ApiResponse<T = unknown> {
  message: string;
  isSuccess: boolean;
  error: ApiError | null;
  data?: T;
}

export interface ApiError {
  message: string;
  detail: string;
  type: number;
  fields: Record<string, unknown>;
}

export interface LoginRequest {
  Username: string;
  Password: string;
}
