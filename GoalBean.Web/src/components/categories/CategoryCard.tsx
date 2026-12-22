import type { Category } from "../../types/categories";

interface CategoryCardProps {
  category: Category;
  isAdmin: boolean;
  onEdit: (category: Category) => void;
  onDelete: (category: Category) => void;
}

export default function CategoryCard({
  category,
  isAdmin,
  onEdit,
  onDelete,
}: CategoryCardProps) {
  return (
    <article className="category-card">
      <span className="category-label">
        Menu category
      </span>

      <h3>{category.name}</h3>

      {isAdmin && (
        <div className="category-actions">
          <button
            className="outline-button"
            onClick={() => onEdit(category)}
          >
            Edit
          </button>

          <button
            className="category-delete-button"
            onClick={() => onDelete(category)}
          >
            Delete
          </button>
        </div>
      )}
    </article>
  );
}