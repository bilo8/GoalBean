import { useState, type FormEvent } from "react";
import type {
  Category,
  CategoryUpsertDto,
} from "../../types/categories";

interface CategoryFormProps {
  category: Category | null;
  onClose: () => void;
  onSave: (dto: CategoryUpsertDto) => Promise<void>;
}

export default function CategoryForm({
  category,
  onClose,
  onSave,
}: CategoryFormProps) {
  const [name, setName] = useState(category?.name ?? "");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!name.trim()) {
      setError("Enter a category name.");
      return;
    }

    setBusy(true);
    setError("");

    try {
      await onSave({ name: name.trim() });
    } catch (err) {
      setError(err instanceof Error ? err.message : "Save failed.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="category-overlay">
      <form
        className="category-dialog"
        role="dialog"
        aria-modal="true"
        aria-labelledby="category-form-title"
        onSubmit={handleSubmit}
      >
        <h2 id="category-form-title">
          {category ? "Edit category" : "Add category"}
        </h2>

        <label htmlFor="category-name">Category name</label>

        <input
          id="category-name"
          value={name}
          onChange={(event) => setName(event.target.value)}
          maxLength={100}
          required
          autoFocus
        />

        {error && <p role="alert">{error}</p>}

        <div className="category-actions">
          <button
            type="button"
            className="outline-button"
            onClick={onClose}
            disabled={busy}
          >
            Cancel
          </button>

          <button
            type="submit"
            className="category-primary"
            disabled={busy}
          >
            {busy ? "Saving..." : "Save category"}
          </button>
        </div>
      </form>
    </div>
  );
}