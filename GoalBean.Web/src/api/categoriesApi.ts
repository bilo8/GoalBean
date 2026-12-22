import { getCsrfToken } from "./authApi";
import type {
  Category,
  CategoryUpsertDto,
} from "../types/categories";

async function checkResponse(response: Response) {
  if (response.ok) return;

  if (response.status === 401) {
    throw new Error("Please log in again.");
  }

  if (response.status === 403) {
    throw new Error("Admin access is required.");
  }

  const body = await response.json().catch(() => null);

  throw new Error(
    body?.message ?? `Request failed (${response.status}).`
  );
}

export async function getCategories(
  signal?: AbortSignal
): Promise<Category[]> {
  const response = await fetch("/api/categories", {
    credentials: "include",
    cache: "no-store",
    signal,
  });

  await checkResponse(response);

  if (response.status === 204) return [];

  return response.json();
}

export async function saveCategory(
  dto: CategoryUpsertDto,
  id?: number
): Promise<Category> {
  const token = await getCsrfToken();

  const response = await fetch(
    id === undefined ? "/api/categories" : `/api/categories/${id}`,
    {
      method: id === undefined ? "POST" : "PUT",
      credentials: "include",
      headers: {
        "Content-Type": "application/json",
        "X-CSRF-TOKEN": token,
      },
      body: JSON.stringify(dto),
    }
  );

  await checkResponse(response);
  return response.json();
}

export async function deleteCategory(id: number): Promise<void> {
  const token = await getCsrfToken();

  const response = await fetch(`/api/categories/${id}`, {
    method: "DELETE",
    credentials: "include",
    headers: {
      "X-CSRF-TOKEN": token,
    },
  });

  await checkResponse(response);
}