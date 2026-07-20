import { useTranslation } from "react-i18next";
import "./styles.scss";

function WidgetComponent({ amount }: { amount: number }) {
  const { t } = useTranslation();

  const formatted = new Intl.NumberFormat("uk-UA", {
    style: "currency",
    currency: "UAH",
    maximumFractionDigits: 0,
  }).format(amount);

  return (
    <div className="widget">
      <div className="header">
        <span className="label">{t("total-economy-header")}</span>
      </div>
      <div className="body">
        <span className="value">{formatted}</span>
      </div>
    </div>
  );
}

export default WidgetComponent;
