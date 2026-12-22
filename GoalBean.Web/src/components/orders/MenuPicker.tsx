import { useState } from "react";
import type { Category, Product } from "../../types/products";

interface MenuPickerProps {
  products: Product[];
  categories: Category[];
  disabled: boolean;
  onAdd: (productId: number) => void;
}

export default function MenuPicker({
  products,
  categories,
  disabled,
  onAdd,
}: MenuPickerProps) {
  const [search, setSearch] = useState("");
  const [categoryId, setCategoryId] = useState("");

  const filtered = products.filter((product) =>
    product.isAvailable &&
    product.name.toLowerCase().includes(search.trim().toLowerCase()) &&
    (!categoryId || product.categoryId === Number(categoryId))
  );

  return (
    <section className="order-menu">
      <h2>Menu</h2>

      <div className="order-menu-filters">
        <input
          aria-label="Search menu"
          placeholder="Search drinks or snacks..."
          value={search}
          onChange={(event) => setSearch(event.target.value)}
        />

        <select
          aria-label="Menu category"
          value={categoryId}
          onChange={(event) => setCategoryId(event.target.value)}
        >
          <option value="">All categories</option>

          {categories.map((category) => (
            <option key={category.categoryId} value={category.categoryId}>
              {category.name}
            </option>
          ))}
        </select>
      </div>

      <div className="order-menu-grid">
        {filtered.map((product) => (
          <button
            key={product.productId}
            type="button"
            className="order-menu-item"
            disabled={disabled}
            onClick={() => onAdd(product.productId)}
          >
            <strong>{product.name}</strong>

            <span>
              ${product.priceUSD.toFixed(2)} <b>+</b>
            </span>
          </button>
        ))}
      </div>

      {filtered.length === 0 && <p>No matching products.</p>}
    </section>
  );
}