import { useParams } from "react-router";
import { navigation } from "../config/navigation";

interface ModulePageProps {
  isAdmin: boolean;
}

export default function ModulePage({
  isAdmin,
}: ModulePageProps) {
  const { section } = useParams();

  const item = navigation.find(
    (entry) => entry.path === `/workspace/${section}`
  );

  if (!item) return <p>Page not found.</p>;

  if (item.adminOnly && !isAdmin) {
    return <p>Access denied.</p>;
  }

  return (
    <section>
      <h1>{item.label}</h1>
      <p className="muted-text">
        This page is ready for its management interface.
      </p>
    </section>
  );
}