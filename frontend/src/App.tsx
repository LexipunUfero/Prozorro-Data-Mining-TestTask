import { BrowserRouter, Routes, Route } from "react-router-dom";
import MainLayout from "./ui/layouts/mainLayout/mainLayout";
import OverviewPage from "./ui/pages/overviewPage";
import NotFoundPage from "./ui/pages/notFoundPage/notFoundPage";

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<MainLayout />}>
          <Route path="/" element={<OverviewPage />} />

          <Route path="*" element={<NotFoundPage />} />
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
