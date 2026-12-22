import { getCsrfToken } from "./authApi";
import type {
  Product,
  ProductUpsertDto,
} from "../types/products";

async function readList<T>(
  path: string,
  signal?: AbortSignal
): Promise<T[]> {
  const response = await fetch(path, {
    credentials: "include",
    signal,
    cache: "no-store",
  });

  if (response.status === 204) return [];

  if (!response.ok) {
    throw new Error(`Could not load data (${response.status}).`);
  }

  return response.json();
}

export function getProducts(
  includeUnavailable: boolean,
  signal?: AbortSignal
) {
  return readList<Product>(
    `/api/products?includeUnavailable=${includeUnavailable}`,
    signal
  );
}

export { getCategories } from "./categoriesApi";

export async function saveProduct(
  dto: ProductUpsertDto,
  id?: number
): Promise<Product> {
  const token = await getCsrfToken();

  const response = await fetch(
    id === undefined ? "/api/products" : `/api/products/${id}`,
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

  if (!response.ok) {
    throw new Error(`Could not save product (${response.status}).`);
  }

  return response.json();
}

export async function setProductAvailability(
  id: number,
  isAvailable: boolean
): Promise<Product> {
  const token = await getCsrfToken();

  const response = await fetch(
    `/api/products/${id}/availability`,
    {
      method: "PATCH",
      credentials: "include",
      headers: {
        "Content-Type": "application/json",
        "X-CSRF-TOKEN": token,
      },
      body: JSON.stringify({ isAvailable }),
    }
  );

  if (!response.ok) {
    throw new Error(`Could not update availability (${response.status}).`);
  }

  return response.json();
}