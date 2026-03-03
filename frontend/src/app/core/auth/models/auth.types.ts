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
  fields: Record<string, string[]>;
}

export interface LoginRequest {
  Username: string;
  Password: string;
}

export interface RegisterRequest {
  Username: string;
  Password: string;
  Email: string;
  PublicKeyEncryption: string;
  PublicKeySigning: string;
  FirstName: string;
  MiddleName: string;
  LastName: string;
}
