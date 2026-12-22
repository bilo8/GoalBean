import type { CafeOrder } from "../../types/orders";
import OrderItemRow from "./OrderItemRow";

interface OrderCartProps {
  order: CafeOrder | null;
  busy: boolean;
  onQuantity: (itemId: number, quantity: number) => void;
  onRemove: (itemId: number) => void;
}

export default function OrderCart({
  order,
  busy,
  onQuantity,
  onRemove,
}: OrderCartProps) {
  const editable = order?.status === "Open";

  return (
    <aside className="order-cart">
      <h2>Current bill</h2>

      {!order ? (
        <p className="muted-text">Select a table to begin.</p>
      ) : (
        <>
          <div className="order-cart-heading">
            <strong>Table {order.tableNumber}</strong>
            <span>Order #{order.cafeOrderId}</span>
          </div>

          {order.orderItems.length === 0 && (
            <p className="muted-text">Add a product from the menu.</p>
          )}

          <div className="order-cart-items">
            {order.orderItems.map((item) => (
              <OrderItemRow
                key={item.orderItemId}
                item={item}
                busy={busy || !editable}
                onQuantity={onQuantity}
                onRemove={onRemove}
              />
            ))}
          </div>

          <div className="order-totals">
            <div>
              <span>Total USD</span>
              <strong>${order.totalUSD.toFixed(2)}</strong>
            </div>

            <div>
              <span>Total LBP</span>
              <strong>{order.totalLBP.toLocaleString("en-US")} LBP</strong>
            </div>
          </div>

          {!editable && <p>Order status: {order.status}</p>}
        </>
      )}
    </aside>
  );
}