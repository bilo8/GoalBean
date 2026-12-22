import { useState, type FormEvent } from "react";
import type {
  CafeTable,
  TableUpsertDto,
} from "../../types/tables";

interface TableFormProps {
  table: CafeTable | null;
  onClose: () => void;
  onSave: (dto: TableUpsertDto) => Promise<void>;
}

export default function TableForm({
  table,
  onClose,
  onSave,
}: TableFormProps) {
  const [number, setNumber] = useState(
    String(table?.tableNumber ?? "")
  );

  const [seats, setSeats] = useState(
    String(table?.seatCapacity ?? 4)
  );

  const [active, setActive] = useState(table?.isActive ?? true);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    setBusy(true);
    setError("");

    try {
      await onSave({
        tableNumber: Number(number),
        seatCapacity: Number(seats),
        isActive: active,
      });
    } catch (err) {
      setError(
        err instanceof Error ? err.message : "Save failed."
      );
    } finally {
      setBusy(false);
    }
  }

  return (
    <div className="table-overlay">
      <form
        className="table-form"
        role="dialog"
        aria-modal="true"
        aria-labelledby="table-form-title"
        onSubmit={handleSubmit}
      >
        <h2 id="table-form-title">
          {table ? "Edit table" : "Add table"}
        </h2>

        <label htmlFor="table-number">Table number</label>

        <input
          id="table-number"
          type="number"
          min="1"
          step="1"
          value={number}
          onChange={(event) => setNumber(event.target.value)}
          required
          autoFocus
        />

        <label htmlFor="table-seats">Seat capacity</label>

        <input
          id="table-seats"
          type="number"
          min="1"
          step="1"
          value={seats}
          onChange={(event) => setSeats(event.target.value)}
          required
        />

        <label className="table-checkbox">
          <input
            type="checkbox"
            checked={active}
            onChange={(event) => setActive(event.target.checked)}
          />
          Active table
        </label>

        {error && <p role="alert">{error}</p>}

        <div className="table-actions">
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
            className="table-primary"
            disabled={busy}
          >
            {busy ? "Saving..." : "Save table"}
          </button>
        </div>
      </form>
    </div>
  );
}