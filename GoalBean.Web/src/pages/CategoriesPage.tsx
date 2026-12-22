import { useEffect, useState } from "react";

import {
  getCategories,
  saveCategory,
  deleteCategory,
} from "../api/categoriesApi";

import CategoryCard from "../components/categories/CategoryCard";
import CategoryForm from "../components/categories/CategoryForm";
import DeleteCategoryDialog from "../components/categories/DeleteCategoryDialog";

import type {
  Category,
  CategoryUpsertDto,
} from "../types/categories";

import "../styles/categories.css";

interface CategoriesPageProps {
  isAdmin: boolean;
}

export default function CategoriesPage({
  isAdmin,
}: CategoriesPageProps) {
  const [categories, setCategories] = useState<Category[]>([]);
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [formOpen, setFormOpen] = useState(false);
  const [editing, setEditing] = useState<Category | null>(null);
  const [deleting, setDeleting] = useState<Category | null>(null);

  useEffect(() => {
    const controller = new AbortController();

    getCategories(controller.signal)
      .then((data) => {
        if (!controller.signal.aborted) setCategories(data);
      })
      .catch((err) => {
        if (!controller.signal.aborted) {
          setError(
            err instanceof Error ? err.message : "Loading failed."
          );
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, []);

  const filtered = categories.filter((category) =>
    category.name.toLowerCase().includes(search.trim().toLowerCase())
  );

  function openCreate() {
    setEditing(null);
    setFormOpen(true);
  }

  function openEdit(category: Category) {
    setEditing(category);
    setFormOpen(true);
  }

  async function handleSave(dto: CategoryUpsertDto) {
    const saved = await saveCategory(dto, editing?.categoryId);

    setCategories((previous) =>
      [
        ...previous.filter((c) => c.categoryId !== saved.categoryId),
        saved,
      ].sort((a, b) => a.name.localeCompare(b.name))
    );

    setFormOpen(false);
    setEditing(null);
  }

  async function handleDelete() {
    if (!deleting) return;

    await deleteCategory(deleting.categoryId);

    setCategories((previous) =>
      previous.filter((c) => c.categoryId !== deleting.categoryId)
    );

    setDeleting(null);
  }

  return (
    <section className="categories-page">
      <div className="categories-heading">
        <div>
          <h1>Categories</h1>
          <p className="muted-text">Organize your café menu.</p>
        </div>

        {isAdmin && (
          <button className="category-primary" onClick={openCreate}>
            + Add category
          </button>
        )}
      </div>

      <input
        className="category-search"
        aria-label="Search categories"
        placeholder="Search categories..."
        value={search}
        onChange={(event) => setSearch(event.target.value)}
      />

      {loading && <p>Loading categories...</p>}
      {error && <p role="alert">{error}</p>}

      {!loading && !error && filtered.length === 0 && (
        <p>No categories found.</p>
      )}

      <div className="categories-grid">
        {filtered.map((category) => (
          <CategoryCard
            key={category.categoryId}
            category={category}
            isAdmin={isAdmin}
            onEdit={openEdit}
            onDelete={setDeleting}
          />
        ))}
      </div>

      {formOpen && (
        <CategoryForm
          category={editing}
          onClose={() => setFormOpen(false)}
          onSave={handleSave}
        />
      )}

      {deleting && (
        <DeleteCategoryDialog
          category={deleting}
          onClose={() => setDeleting(null)}
          onConfirm={handleDelete}
        />
      )}
    </section>
  );
}