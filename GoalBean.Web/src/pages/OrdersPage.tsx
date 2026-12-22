import { useEffect, useState } from "react";

import {
  getOpenOrders,
  getOrder,
  openOrder,
  addOrderItem,
  updateOrderItem,
  removeOrderItem,
} from "../api/ordersApi";

import { getTables } from "../api/tablesApi";
import { getProducts } from "../api/productsApi";
import { getCategories } from "../api/categoriesApi";

import TablePicker from "../components/orders/TablePicker";
import MenuPicker from "../components/orders/MenuPicker";
import OrderCart from "../components/orders/OrderCart";

import type { CafeOrder } from "../types/orders";
import type { CafeTable } from "../types/tables";
import type { Product, Category } from "../types/products";

import "../styles/orders.css";

export default function OrdersPage() {
  const [tables, setTables] = useState<CafeTable[]>([]);
  const [products, setProducts] = useState<Product[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [orders, setOrders] = useState<CafeOrder[]>([]);
  const [selected, setSelected] = useState<CafeOrder | null>(null);

  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [refresh, setRefresh] = useState(0);

  useEffect(() => {
    const controller = new AbortController();

    setLoading(true);
    setError("");

    Promise.all([
      getTables(false, controller.signal),
      getProducts(false, controller.signal),
      getCategories(controller.signal),
      getOpenOrders(controller.signal),
    ])
      .then(([tableList, productList, categoryList, orderList]) => {
        if (controller.signal.aborted) return;

        setTables(tableList);
        setProducts(productList);
        setCategories(categoryList);
        setOrders(orderList);

        setSelected((previous) =>
          previous
            ? orderList.find(
                (order) => order.cafeOrderId === previous.cafeOrderId
              ) ?? null
            : null
        );
      })
      .catch((err) => {
        if (!controller.signal.aborted) {
          setError(err instanceof Error ? err.message : "Loading failed.");
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, [refresh]);

  const occupiedIds = new Set(
    orders.map((order) => order.cafeTableId)
  );

  function updateLocalOrder(order: CafeOrder) {
    setSelected(order);

    setOrders((previous) => [
      ...previous.filter(
        (item) => item.cafeOrderId !== order.cafeOrderId
      ),
      order,
    ]);
  }

  async function runAction(action: () => Promise<CafeOrder>) {
    if (busy) return;

    setBusy(true);
    setError("");

    try {
      const order = await action();
      updateLocalOrder(order);
    } catch (err) {
      setError(
        err instanceof Error ? err.message : "Order request failed."
      );

      // Reload before retrying in case the request already succeeded.
      setSelected(null);
      setRefresh((value) => value + 1);
    } finally {
      setBusy(false);
    }
  }

  function selectTable(tableId: number) {
    const existing = orders.find(
      (order) => order.cafeTableId === tableId
    );

    if (existing) {
      void runAction(() => getOrder(existing.cafeOrderId));
    } else {
      void runAction(() => openOrder(tableId));
    }
  }

  function handleAdd(productId: number) {
    if (!selected) return;

    const orderId = selected.cafeOrderId;
    void runAction(() => addOrderItem(orderId, productId));
  }

  function handleQuantity(itemId: number, quantity: number) {
    if (!selected) return;

    const orderId = selected.cafeOrderId;

    void runAction(() =>
      updateOrderItem(orderId, itemId, quantity)
    );
  }

  function handleRemove(itemId: number) {
    if (!selected) return;

    const orderId = selected.cafeOrderId;
    void runAction(() => removeOrderItem(orderId, itemId));
  }

  return (
    <section className="orders-page">
      <div className="orders-heading">
        <div>
          <h1>Order Taking</h1>
          <p className="muted-text">Select a table and add menu items.</p>
        </div>

        <button
          type="button"
          className="outline-button"
          disabled={busy || loading}
          onClick={() => setRefresh((value) => value + 1)}
        >
          Refresh
        </button>
      </div>

      {error && <p className="order-error" role="alert">{error}</p>}

      {loading ? (
        <p>Loading order workspace...</p>
      ) : (
        <>
          <TablePicker
            tables={tables}
            occupiedIds={occupiedIds}
            selectedId={selected?.cafeTableId ?? null}
            busy={busy}
            onSelect={selectTable}
          />

          <div className="order-workspace">
            <MenuPicker
              products={products}
              categories={categories}
              disabled={busy || selected?.status !== "Open"}
              onAdd={handleAdd}
            />

            <OrderCart
              order={selected}
              busy={busy}
              onQuantity={handleQuantity}
              onRemove={handleRemove}
            />
          </div>
        </>
      )}
    </section>
  );
}