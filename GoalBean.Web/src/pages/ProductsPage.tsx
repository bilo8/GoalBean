import { useEffect, useState } from "react";
import {
  getCategories,
  getProducts,
  saveProduct,
  setProductAvailability,
} from "../api/productsApi";

import ProductCard from "../components/products/ProductCard";
import ProductFilters from "../components/products/ProductFilters";
import ProductForm from "../components/products/ProductForm";

import type {
  Category,
  Product,
  ProductUpsertDto,
} from "../types/products";

import "../styles/products.css";

interface ProductsPageProps {
  isAdmin: boolean;
}

export default function ProductsPage({
  isAdmin,
}: ProductsPageProps) {
  const [products, setProducts] = useState<Product[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);

  const [search, setSearch] = useState("");
  const [categoryId, setCategoryId] = useState("");

  const [formOpen, setFormOpen] = useState(false);
  const [editing, setEditing] = useState<Product | null>(null);

  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState<number | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    const controller = new AbortController();

    Promise.all([
      getProducts(isAdmin, controller.signal),
      getCategories(controller.signal),
    ])
      .then(([productList, categoryList]) => {
        setProducts(productList);
        setCategories(categoryList);
      })
      .catch(() => {
        if (!controller.signal.aborted) {
          setError("Could not load products.");
        }
      })
      .finally(() => {
        if (!controller.signal.aborted) setLoading(false);
      });

    return () => controller.abort();
  }, [isAdmin]);

  const filteredProducts = products.filter((product) => {
    const matchesSearch = product.name
      .toLowerCase()
      .includes(search.trim().toLowerCase());

    const matchesCategory =
      !categoryId || product.categoryId === Number(categoryId);

    return matchesSearch && matchesCategory;
  });

  function openCreate() {
    setEditing(null);
    setFormOpen(true);
  }

  function openEdit(product: Product) {
    setEditing(product);
    setFormOpen(true);
  }

  function replaceProduct(updated: Product) {
    setProducts((previous) =>
      previous.map((product) =>
        product.productId === updated.productId
          ? updated
          : product
      )
    );
  }

  async function handleSave(dto: ProductUpsertDto) {
    const saved = await saveProduct(dto, editing?.productId);

    if (editing) {
      replaceProduct(saved);
    } else {
      setProducts((previous) => [...previous, saved]);
    }

    setFormOpen(false);
    setEditing(null);
  }

  async function handleToggle(product: Product) {
    setBusyId(product.productId);
    setError("");

    try {
      const updated = await setProductAvailability(
        product.productId,
        !product.isAvailable
      );

      replaceProduct(updated);
    } catch (err) {
      setError(
        err instanceof Error ? err.message : "Update failed."
      );
    } finally {
      setBusyId(null);
    }
  }

  return (
    <section>
      <div className="products-heading">
        <div>
          <h1>Products</h1>
          <p className="muted-text">
            Manage your Goal & Bean menu.
          </p>
        </div>

        {isAdmin && (
          <button className="product-primary" onClick={openCreate}>
            + Add product
          </button>
        )}
      </div>

      <ProductFilters
        search={search}
        categoryId={categoryId}
        categories={categories}
        onSearch={setSearch}
        onCategory={setCategoryId}
      />

      {error && <p role="alert">{error}</p>}

      {loading && <p>Loading products...</p>}

      {!loading && !error && filteredProducts.length === 0 && (
        <p>No products found.</p>
      )}

      <div className="products-grid">
        {filteredProducts.map((product) => (
          <ProductCard
            key={product.productId}
            product={product}
            category={categories.find(
              (category) => category.categoryId === product.categoryId
            )}
            isAdmin={isAdmin}
            busy={busyId !== null}
            onEdit={openEdit}
            onToggle={(item) => void handleToggle(item)}
          />
        ))}
      </div>

      {formOpen && (
        <ProductForm
          product={editing}
          categories={categories}
          onClose={() => setFormOpen(false)}
          onSave={handleSave}
        />
      )}
    </section>
  );
}