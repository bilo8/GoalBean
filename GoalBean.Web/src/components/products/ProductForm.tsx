import { useEffect, useState, type FormEvent } from "react";
import type {
  Category,
  Product,
  ProductUpsertDto,
} from "../../types/products";

interface ProductFormProps {
  product: Product | null;
  categories: Category[];
  onClose: () => void;
  onSave: (dto: ProductUpsertDto) => Promise<void>;
}

export default function ProductForm({
  product,
  categories,
  onClose,
  onSave,
}: ProductFormProps) {
  const [name, setName] = useState(product?.name ?? "");
  const [price, setPrice] = useState(
    product ? String(product.priceUSD) : ""
  );
  const [categoryId, setCategoryId] = useState(
    product ? String(product.categoryId) : ""
  );
  const [available, setAvailable] = useState(
    product?.isAvailable ?? true
  );

  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    function handleKey(event: KeyboardEvent) {
      if (event.key === "Escape" && !busy) onClose();
    }

    window.addEventListener("keydown", handleKey);
    return () => window.removeEventListener("keydown", handleKey);
  }, [onClose, busy]);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!name.trim() || Number(price) <= 0 || !categoryId) {
      setError("Enter a name, valid price and category.");
      return;
    }

    setBusy(true);
    setError("");

    try {
      await onSave({
        name: name.trim(),
        priceUSD: Number(price),
        categoryId: Number(categoryId),
        isAvailable: available,
      });
    } catch (err) {
      setError(
        err instanceof Error ? err.message : "Save failed."
      );
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="product-overlay">
      <form
        className="product-form"
        role="dialog"
        aria-modal="true"
        aria-labelledby="product-form-title"
        onSubmit={handleSubmit}
      >
        <h2 id="product-form-title">
          {product ? "Edit product" : "Add product"}
        </h2>

        <label htmlFor="product-name">Product name</label>
        <input
          id="product-name"
          value={name}
          onChange={(event) => setName(event.target.value)}
          maxLength={100}
          autoFocus
          required
        />

        <label htmlFor="product-price">Price (USD)</label>
        <input
          id="product-price"
          type="number"
          min="0.01"
          step="0.01"
          value={price}
          onChange={(event) => setPrice(event.target.value)}
          required
        />

        <label htmlFor="product-category">Category</label>
        <select
          id="product-category"
          value={categoryId}
          onChange={(event) => setCategoryId(event.target.value)}
          required
        >
          <option value="">Select category</option>

          {categories.map((category) => (
            <option
              key={category.categoryId}
              value={category.categoryId}
            >
              {category.name}
            </option>
          ))}
        </select>

        <label className="product-checkbox">
          <input
            type="checkbox"
            checked={available}
            onChange={(event) => setAvailable(event.target.checked)}
          />
          Available
        </label>

        {error && <p role="alert">{error}</p>}

        <div className="product-actions">
          <button
            type="button"
            className="outline-button"
            onClick={onClose}
            disabled={busy}
          >
            Cancel
          </button>

          <button className="product-primary" disabled={busy}>
            {busy ? "Saving..." : "Save product"}
          </button>
        </div>
      </form>
    </div>
  );
}