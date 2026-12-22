interface DashboardSummary {
  activeTables: number;
  openOrders: number;
  availableProducts: number;
  categories: number;
}

async function countItems(
  path: string,
  signal?: AbortSignal
): Promise<number> {
  const response = await fetch(path, {
    credentials: "include",
    cache: "no-store",
    signal,
  });

  if (response.status === 204) return 0;

  if (!response.ok) {
    throw new Error(`Request failed: ${path}`);
  }

  const items: unknown[] = await response.json();
  return items.length;
}

export async function getDashboardSummary(
  signal?: AbortSignal
): Promise<DashboardSummary> {
  const [
    activeTables,
    openOrders,
    availableProducts,
    categories,
  ] = await Promise.all([
    countItems("/api/cafetables", signal),
    countItems("/api/orders/open", signal),
    countItems("/api/products", signal),
    countItems("/api/categories", signal),
  ]);

  return {
    activeTables,
    openOrders,
    availableProducts,
    categories,
  };
}

export type { DashboardSummary };