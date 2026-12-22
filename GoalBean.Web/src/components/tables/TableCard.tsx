import type { CafeTable } from "../../types/tables";

interface TableCardProps {
  table: CafeTable;
  occupied: boolean;
  isAdmin: boolean;
  onEdit: (table: CafeTable) => void;
}

export default function TableCard({
  table,
  occupied,
  isAdmin,
  onEdit,
}: TableCardProps) {
  const status = !table.isActive
    ? "Inactive"
    : occupied
      ? "Occupied"
      : "Available";

  return (
    <article className="cafe-table-card">
      <span className={`table-status ${status.toLowerCase()}`}>
        {status}
      </span>

      <h2>Table {table.tableNumber}</h2>

      <p className="muted-text">
        {table.seatCapacity} seats
      </p>

      {isAdmin && (
        <button
          className="outline-button"
          onClick={() => onEdit(table)}
        >
          Edit table
        </button>
      )}
    </article>
  );
}