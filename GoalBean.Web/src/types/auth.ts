export interface LoginDto {
  username: string;
  password: string;
  rememberMe: boolean;
}

export interface AuthUser {
  id: number;
  fullName: string;
  username: string;
  roles: string[];
}