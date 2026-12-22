import type { Category, Product } from "../../types/products";

interface ProductCardProps {
  product: Product;
  category?: Category;
  isAdmin: boolean;
  busy: boolean;
  onEdit: (product: Product) => void;
  onToggle: (product: Product) => void;
}

export default function ProductCard({
  product,
  category,
  isAdmin,
  busy,
  onEdit,
  onToggle,
}: ProductCardProps) {
  return (
    <article className="product-card">
      <div className="product-card-top">
        <span className="product-category">
          {category?.name ?? "Unknown category"}
        </span>

        <span
          className={`product-status ${
            product.isAvailable ? "available" : "sold-out"
          }`}
        >
          {product.isAvailable ? "Available" : "Sold out"}
        </span>
      </div>

      <h3>{product.name}</h3>

      <p className="product-price">
        ${product.priceUSD.toFixed(2)}
      </p>

      {isAdmin && (
        <div className="product-actions">
          <button
            className="outline-button"
            onClick={() => onEdit(product)}
            disabled={busy}
          >
            Edit
          </button>

          <button
            className="outline-button"
            onClick={() => onToggle(product)}
            disabled={busy}
          >
            {product.isAvailable ? "Mark sold out" : "Mark available"}
          </button>
        </div>
      )}
    </article>
  );
}