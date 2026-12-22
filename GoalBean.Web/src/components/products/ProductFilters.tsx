import type { Category } from "../../types/products";

interface ProductFiltersProps {
  search: string;
  categoryId: string;
  categories: Category[];
  onSearch: (value: string) => void;
  onCategory: (value: string) => void;
}

export default function ProductFilters({
  search,
  categoryId,
  categories,
  onSearch,
  onCategory,
}: ProductFiltersProps) {
  return (
    <div className="product-filters">
      <input
        aria-label="Search products"
        placeholder="Search products..."
        value={search}
        onChange={(event) => onSearch(event.target.value)}
      />

      <select
        aria-label="Filter by category"
        value={categoryId}
        onChange={(event) => onCategory(event.target.value)}
      >
        <option value="">All categories</option>

        {categories.map((category) => (
          <option
            key={category.categoryId}
            value={category.categoryId}
          >
            {category.name}
          </option>
        ))}
      </select>
    </div>
  );
}