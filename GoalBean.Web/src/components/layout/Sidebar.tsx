import { NavLink } from "react-router";
import { navigation } from "../../config/navigation";

interface SidebarProps {
  isAdmin: boolean;
}

export default function Sidebar({ isAdmin }: SidebarProps) {
  return (
    <aside className="dashboard-sidebar">
      <div className="sidebar-brand">
        <span className="brand-mark">G&B</span>

        <div>
          <strong>Goal & Bean</strong>
          <small>Café Management</small>
        </div>
      </div>

      <nav className="sidebar-nav" aria-label="Main navigation">
        {navigation
          .filter((item) => !item.adminOnly || isAdmin)
          .map((item) => (
            <NavLink
              key={item.path}
              to={item.path}
              end={item.path === "/"}
              className={({ isActive }) =>
                `sidebar-link${isActive ? " active" : ""}`
              }
            >
              {item.label}
            </NavLink>
          ))}
      </nav>

      <div className="sidebar-footer">
        Coffee · Football · Friends
      </div>
    </aside>
  );
}