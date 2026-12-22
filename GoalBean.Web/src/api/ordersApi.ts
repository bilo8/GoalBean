import { getCsrfToken } from "./authApi";
import type { CafeOrder } from "../types/orders";

async function orderRequest<T>(
  path: string,
  options: RequestInit = {}
): Promise<T> {
  const response = await fetch(path, {
    ...options,
    credentials: "include",
    cache: "no-store",
  });

  if (response.status === 401) {
    throw new Error("Please log in again.");
  }

  if (response.status === 409) {
    throw new Error(
      "The order or table has changed. Refresh and try again."
    );
  }

  if (!response.ok) {
    const body = await response.json().catch(() => null);

    throw new Error(
      body?.message ??
      body?.error ??
      `Request failed (${response.status}).`
    );
  }

  if (response.status === 204) return [] as T;

  return response.json();
}

async function writeOrder<T>(
  path: string,
  method: string,
  body?: object
): Promise<T> {
  const token = await getCsrfToken();

  return orderRequest<T>(path, {
    method,
    headers: {
      "Content-Type": "application/json",
      "X-CSRF-TOKEN": token,
    },
    body: body === undefined ? undefined : JSON.stringify(body),
  });
}

export function getOpenOrders(signal?: AbortSignal) {
  return orderRequest<CafeOrder[]>("/api/orders/open", { signal });
}

export function getOrder(id: number) {
  return orderRequest<CafeOrder>(`/api/orders/${id}`);
}

export function openOrder(cafeTableId: number) {
  return writeOrder<CafeOrder>("/api/orders/open", "POST", {
    cafeTableId,
  });
}

export function addOrderItem(
  orderId: number,
  productId: number,
  quantity = 1
) {
  return writeOrder<CafeOrder>(
    `/api/orders/${orderId}/items`,
    "POST",
    { productId, quantity }
  );
}

export function updateOrderItem(
  orderId: number,
  itemId: number,
  quantity: number
) {
  return writeOrder<CafeOrder>(
    `/api/orders/${orderId}/items/${itemId}`,
    "PUT",
    { quantity }
  );
}

export function removeOrderItem(orderId: number, itemId: number) {
  return writeOrder<CafeOrder>(
    `/api/orders/${orderId}/items/${itemId}`,
    "DELETE"
  );
}