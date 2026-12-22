import { useEffect, useState } from "react";

import {
  getTables,
  getOpenOrders,
  saveTable,
} from "../api/tablesApi";

import TableCard from "../components/tables/TableCard";
import TableForm from "../components/tables/TableForm";

import type {
  CafeTable,
  OpenOrderSummary,
  TableUpsertDto,
} from "../types/tables";

import "../styles/tables.css";

interface TablesPageProps {
  isAdmin: boolean;
}

export default function TablesPage({
  isAdmin,
}: TablesPageProps) {
  const [tables, setTables] = useState<CafeTable[]>([]);
  const [orders, setOrders] = useState<OpenOrderSummary[]>([]);

  const [editing, setEditing] = useState<CafeTable | null>(null);
  const [formOpen, setFormOpen] = useState(false);

  const [filter, setFilter] = useState("All");
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [refresh, setRefresh] = useState(0);

  useEffect(() => {
    const controller = new AbortController();

    setLoading(true);
    setError("");

    Promise.all([
      getTables(isAdmin, controller.signal),
      getOpenOrders(controller.signal),
    ])
      .then(([tableList, orderList]) => {
        if (controller.signal.aborted) return;

        setTables(tableList);
        setOrders(orderList);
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
  }, [isAdmin, refresh]);

  const occupiedIds = new Set(
    orders.map((order) => order.cafeTableId)
  );

  const filteredTables = tables.filter((table) => {
    if (filter === "Inactive") return !table.isActive;
    if (filter === "Occupied") {
      return table.isActive && occupiedIds.has(table.cafeTableId);
    }
    if (filter === "Available") {
      return table.isActive && !occupiedIds.has(table.cafeTableId);
    }

    return true;
  });

  function openCreate() {
    setEditing(null);
    setFormOpen(true);
  }

  function openEdit(table: CafeTable) {
    setEditing(table);
    setFormOpen(true);
  }

  async function handleSave(dto: TableUpsertDto) {
    await saveTable(dto, editing?.cafeTableId);

    setFormOpen(false);
    setEditing(null);
    setRefresh((value) => value + 1);
  }

  return (
    <section className="tables-page">
      <div className="tables-heading">
        <div>
          <h1>Café Tables</h1>
          <p className="muted-text">
            View table availability and seating.
          </p>
        </div>

        {isAdmin && (
          <button className="table-primary" onClick={openCreate}>
            + Add table
          </button>
        )}
      </div>

      <div className="table-filters">
        <select
          value={filter}
          aria-label="Filter tables by status"
          onChange={(event) => setFilter(event.target.value)}
        >
          <option value="All">All tables</option>
          <option value="Available">Available</option>
          <option value="Occupied">Occupied</option>
          {isAdmin && <option value="Inactive">Inactive</option>}
        </select>

        <button
          className="outline-button"
          onClick={() => setRefresh((value) => value + 1)}
        >
          Refresh
        </button>
      </div>

      {loading && <p>Loading tables...</p>}
      {error && <p role="alert">{error}</p>}

      {!loading && !error && (
        <div className="tables-grid">
          {filteredTables.map((table) => (
            <TableCard
              key={table.cafeTableId}
              table={table}
              occupied={occupiedIds.has(table.cafeTableId)}
              isAdmin={isAdmin}
              onEdit={openEdit}
            />
          ))}
        </div>
      )}

      {!loading && !error && filteredTables.length === 0 && (
        <p>No tables found.</p>
      )}

      {formOpen && isAdmin && (
        <TableForm
          key={editing?.cafeTableId ?? "new"}
          table={editing}
          onClose={() => setFormOpen(false)}
          onSave={handleSave}
        />
      )}
    </section>
  );
}