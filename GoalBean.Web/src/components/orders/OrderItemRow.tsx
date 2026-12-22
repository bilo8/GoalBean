import type { OrderItem } from "../../types/orders";

interface OrderItemRowProps {
  item: OrderItem;
  busy: boolean;
  onQuantity: (itemId: number, quantity: number) => void;
  onRemove: (itemId: number) => void;
}

export default function OrderItemRow({
  item,
  busy,
  onQuantity,
  onRemove,
}: OrderItemRowProps) {
  return (
    <div className="order-item-row">
      <div className="order-item-title">
        <strong>{item.productName}</strong>
        <span>${item.lineTotalUSD.toFixed(2)}</span>
      </div>

      <div className="order-quantity">
        <button
          type="button"
          aria-label={`Decrease ${item.productName} quantity`}
          disabled={busy || item.quantity <= 1}
          onClick={() => onQuantity(item.orderItemId, item.quantity - 1)}
        >
          −
        </button>

        <span>{item.quantity}</span>

        <button
          type="button"
          aria-label={`Increase ${item.productName} quantity`}
          disabled={busy || item.quantity >= 100}
          onClick={() => onQuantity(item.orderItemId, item.quantity + 1)}
        >
          +
        </button>

        <button
          type="button"
          className="order-remove"
          disabled={busy}
          onClick={() => onRemove(item.orderItemId)}
        >
          Remove
        </button>
      </div>
    </div>
  );
}