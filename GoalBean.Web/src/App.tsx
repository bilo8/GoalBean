import { useEffect, useState } from "react";
import { Navigate, Route, Routes } from "react-router";
import { getCurrentUser, logout } from "./api/authApi";
import type { AuthUser } from "./types/auth";
import DashboardLayout from "./layouts/DashboardLayout";
import DashboardPage from "./pages/DashboardPage";
import LoginPage from "./pages/LoginPage";
import ModulePage from "./pages/ModulePage";
import ProductsPage from "./pages/ProductsPage";
import CategoriesPage from "./pages/CategoriesPage";
import TablesPage from "./pages/TablesPage";
import OrdersPage from "./pages/OrdersPage";

export default function App() {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;

    getCurrentUser()
      .then((value) => {
        if (active) setUser(value);
      })
      .catch(() => {
        if (active) setUser(null);
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, []);

  async function handleLogout() {
    await logout();
    setUser(null);
  }

  if (loading) return <p>Loading...</p>;

  if (!user) {
    return <LoginPage onLogin={setUser} />;
  }

  return (
    <Routes>
      <Route
        element={
          <DashboardLayout
            user={user}
            onLogout={handleLogout}
          />
        }
      >
        <Route
          path="workspace/products"
          element={
            <ProductsPage isAdmin={user.roles.includes("Admin")} />
          }
        />

        <Route
          path="workspace/categories"
          element={
            <CategoriesPage isAdmin={user.roles.includes("Admin")} />
          }
        />

        <Route
          path="workspace/tables"
          element={
            <TablesPage isAdmin={user.roles.includes("Admin")} />
          }
        />
        <Route
          path="workspace/orders"
          element={<OrdersPage />}
        />
        <Route index element={<DashboardPage user={user} />} />

        <Route
          path="workspace/:section"
          element={<ModulePage isAdmin={user.roles.includes("Admin")} />}
        />

        <Route path="*" element={<Navigate to="/" replace />} />
      </Route>

    </Routes>
  );
}