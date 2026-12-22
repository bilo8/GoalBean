import { getCsrfToken } from "./authApi";
import type {
  CafeTable,
  TableUpsertDto,
  OpenOrderSummary,
} from "../types/tables";

async function readList<T>(
  url: string,
  signal?: AbortSignal
): Promise<T[]> {
  const response = await fetch(url, {
    credentials: "include",
    cache: "no-store",
    signal,
  });

  if (response.status === 204) return [];

  if (!response.ok) {
    throw new Error(`Loading failed (${response.status}).`);
  }

  return response.json();
}

export function getTables(
  isAdmin: boolean,
  signal?: AbortSignal
) {
  return readList<CafeTable>(
    `/api/cafetables?includeInactive=${isAdmin}`,
    signal
  );
}

export function getOpenOrders(signal?: AbortSignal) {
  return readList<OpenOrderSummary>(
    "/api/orders/open",
    signal
  );
}

export async function saveTable(
  dto: TableUpsertDto,
  id?: number
): Promise<CafeTable> {
  const token = await getCsrfToken();

  const response = await fetch(
    id === undefined
      ? "/api/cafetables"
      : `/api/cafetables/${id}`,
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
    const body = await response.json().catch(() => null);

    throw new Error(
      body?.message ?? `Save failed (${response.status}).`
    );
  }

  return response.json();
}