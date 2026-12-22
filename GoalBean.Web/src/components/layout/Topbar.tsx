import { useState } from "react";
import type { AuthUser } from "../../types/auth";

interface TopbarProps {
  user: AuthUser;
  onLogout: () => Promise<void>;
}

export default function Topbar({
  user,
  onLogout,
}: TopbarProps) {
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  async function handleLogout() {
    setBusy(true);
    setError("");

    try {
      await onLogout();
    } catch {
      setError("Logout failed. Please try again.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <header className="dashboard-topbar">
      <div>
        <strong>Goal & Bean Workspace</strong>
        <div className="muted-text">
          {user.fullName} · {user.roles.join(", ")}
        </div>
      </div>

      <div>
        <button
          className="outline-button"
          onClick={() => void handleLogout()}
          disabled={busy}
        >
          {busy ? "Signing out..." : "Logout"}
        </button>

        {error && <p role="alert">{error}</p>}
      </div>
    </header>
  );
}