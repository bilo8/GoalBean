import { useState } from "react";
import type { Category } from "../../types/categories";

interface DeleteCategoryDialogProps {
  category: Category;
  onClose: () => void;
  onConfirm: () => Promise<void>;
}

export default function DeleteCategoryDialog({
  category,
  onClose,
  onConfirm,
}: DeleteCategoryDialogProps) {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");

  async function handleDelete() {
    setBusy(true);
    setError("");

    try {
      await onConfirm();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Delete failed.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="category-overlay">
      <section
        className="category-dialog"
        role="dialog"
        aria-modal="true"
        aria-labelledby="delete-category-title"
      >
        <h2 id="delete-category-title">Delete category?</h2>

        <p>
          Are you sure you want to delete {category.name}?
        </p>

        {error && <p role="alert">{error}</p>}

        <div className="category-actions">
          <button
            className="outline-button"
            onClick={onClose}
            disabled={busy}
            autoFocus
          >
            Cancel
          </button>

          <button
            className="category-delete-button"
            onClick={() => void handleDelete()}
            disabled={busy}
          >
            {busy ? "Deleting..." : "Confirm delete"}
          </button>
        </div>
      </section>
    </div>
  );
}