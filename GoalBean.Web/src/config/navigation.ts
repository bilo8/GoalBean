export interface NavigationItem {
  label: string;
  path: string;
  adminOnly?: boolean;
}

export const navigation: NavigationItem[] = [
  { label: "Dashboard", path: "/" },
  { label: "Products", path: "/workspace/products" },
  { label: "Categories", path: "/workspace/categories" },
  { label: "Tables", path: "/workspace/tables" },
  { label: "Orders", path: "/workspace/orders" },

  {
    label: "Payments",
    path: "/workspace/payments",
    adminOnly: true,
  },
  {
    label: "Receipts",
    path: "/workspace/receipts",
    adminOnly: true,
  },
  {
    label: "Waiters",
    path: "/workspace/waiters",
    adminOnly: true,
  },
  {
    label: "Settings",
    path: "/workspace/settings",
    adminOnly: true,
  },
];