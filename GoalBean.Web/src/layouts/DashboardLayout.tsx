import { Outlet } from "react-router";
import Sidebar from "../components/layout/Sidebar";
import Topbar from "../components/layout/Topbar";
import type { AuthUser } from "../types/auth";
import "../styles/dashboard.css";

interface DashboardLayoutProps {
  user: AuthUser;
  onLogout: () => Promise<void>;
}

export default function DashboardLayout({
  user,
  onLogout,
}: DashboardLayoutProps) {
  return (
    <div className="dashboard-layout">
      <Sidebar isAdmin={user.roles.includes("Admin")} />

      <div className="dashboard-content">
        <Topbar user={user} onLogout={onLogout} />

        <main className="dashboard-main">
          <Outlet />
        </main>
      </div>
    </div>
  );
}