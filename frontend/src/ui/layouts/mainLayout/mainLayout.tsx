import { Outlet } from "react-router-dom";
import "./mainLayout.scss";

export default function MainLayout() {
  return (
    <div className="layout">
      <header>
        <h1>Prozzoro</h1>
      </header>

      <main>
        <Outlet />
      </main>
    </div>
  );
}
