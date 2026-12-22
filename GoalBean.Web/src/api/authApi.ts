import type { AuthUser, LoginDto } from "../types/auth";

export async function getCsrfToken(): Promise<string> {
  const response = await fetch("/api/authentication/csrf", {
    credentials: "include",
    cache: "no-store",
  });

  if (!response.ok) {
    throw new Error("Cannot connect to the API.");
  }

  const data: { token: string } = await response.json();
  return data.token;
}

export async function login(dto: LoginDto): Promise<AuthUser> {
  const token = await getCsrfToken();

  const response = await fetch("/api/authentication/login", {
    method: "POST",
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      "X-CSRF-TOKEN": token,
    },
    body: JSON.stringify(dto),
  });

  if (response.status === 401) {
    throw new Error("Invalid username or password.");
  }

  if (!response.ok) {
    throw new Error(`Login failed (${response.status}).`);
  }

  return response.json();
}

export async function getCurrentUser(): Promise<AuthUser | null> {
  const response = await fetch("/api/authentication/me", {
    credentials: "include",
    cache: "no-store",
  });

  if (response.status === 401) return null;

  if (!response.ok) {
    throw new Error("Cannot check your session.");
  }

  return response.json();
}

export async function logout(): Promise<void> {
  const token = await getCsrfToken();

  const response = await fetch("/api/authentication/logout", {
    method: "POST",
    credentials: "include",
    headers: {
      "X-CSRF-TOKEN": token,
    },
  });

  if (!response.ok) {
    throw new Error("Logout failed.");
  }
}