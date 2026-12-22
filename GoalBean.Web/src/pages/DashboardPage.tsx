import { useEffect, useState } from "react";
import StatCard from "../components/dashboard/StatCard";
import {
  getDashboardSummary,
  type DashboardSummary,
} from "../api/dashboardApi";
import type { AuthUser } from "../types/auth";

interface DashboardPageProps {
  user: AuthUser;
}

export default function DashboardPage({
  user,
}: DashboardPageProps) {
  const [summary, setSummary] =
    useState<DashboardSummary | null>(null);
  const [error, setError] = useState("");

  useEffect(() => {
    const controller = new AbortController();

    getDashboardSummary(controller.signal)
      .then(setSummary)
      .catch(() => {
        if (!controller.signal.aborted) {
          setError("Could not load dashboard data.");
        }
      });

    return () => controller.abort();
  }, []);

  return (
    <section>
      <h1>Dashboard</h1>
      <p className="muted-text">
        Welcome back, {user.fullName}.
      </p>

      {error && <p role="alert">{error}</p>}
      {!summary && !error && <p>Loading dashboard...</p>}

      {summary && (
        <div className="stats-grid">
          <StatCard
            title="Active tables"
            value={summary.activeTables}
          />
          <StatCard
            title="Open orders"
            value={summary.openOrders}
          />
          <StatCard
            title="Available products"
            value={summary.availableProducts}
          />
          <StatCard
            title="Categories"
            value={summary.categories}
          />
        </div>
      )}
    </section>
  );
}