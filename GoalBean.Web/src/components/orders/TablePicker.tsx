import type { CafeTable } from "../../types/tables";

interface TablePickerProps {
  tables: CafeTable[];
  occupiedIds: Set<number | null>;
  selectedId: number | null;
  busy: boolean;
  onSelect: (tableId: number) => void;
}

export default function TablePicker({
  tables,
  occupiedIds,
  selectedId,
  busy,
  onSelect,
}: TablePickerProps) {
  return (
    <section className="order-table-picker">
      <h2>Select a table</h2>

      <div className="order-table-list">
        {tables.map((table) => {
          const occupied = occupiedIds.has(table.cafeTableId);
          const selected = selectedId === table.cafeTableId;

          return (
            <button
              key={table.cafeTableId}
              type="button"
              className={[
                "order-table-button",
                occupied ? "occupied" : "available",
                selected ? "selected" : "",
              ].join(" ")}
              aria-pressed={selected}
              disabled={busy}
              onClick={() => onSelect(table.cafeTableId)}
            >
              <strong>Table {table.tableNumber}</strong>
              <small>{occupied ? "Occupied" : "Open table"}</small>
            </button>
          );
        })}
      </div>

      {tables.length === 0 && <p>No active tables found.</p>}
    </section>
  );
}