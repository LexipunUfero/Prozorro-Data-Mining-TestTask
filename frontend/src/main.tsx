import { createRoot } from "react-dom/client";
import { store } from "./redux/store";
import "./shared/global.scss";
import "./translation/i18n";
import App from "./App.tsx";
import { Provider } from "react-redux";

createRoot(document.getElementById("root")!).render(
  <Provider store={store}>
    <App />
  </Provider>,
);
