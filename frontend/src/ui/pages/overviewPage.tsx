import { useEffect, useState } from "react";
import { useAppDispatch, useAppSelector } from "../../redux/hooks";
import WidgetComponent from "../components/widget/widgetComponent";
import {
  getTopCustomersSlice,
  getTopSuppliersSlice,
  getTotalEconomySlice,
  postCallUpdateSlice,
  type AnalyticState,
} from "../../redux/slices/analytics/analytics";
import TableComponent from "../components/tableComponent/table";
import { ContractSumTableConfigs } from "../components/tableComponent/configs/tableConfigs";
import { useTranslation } from "react-i18next";
import ChartComponent from "../components/chartComponent/chartComponent";
import "./overviewPage.scss";

function OverviewPage() {
  const dispatch = useAppDispatch();
  const { t } = useTranslation();
  const [isTablesShown, setIsTablesShown] = useState<boolean>(true);

  const { totalEconomy, topCustomers, topSuppliers } =
    useAppSelector<AnalyticState>((state) => state.analyticsSlice);
  useEffect(() => {
    dispatch(getTopCustomersSlice(5));
    dispatch(getTopSuppliersSlice(5));
    dispatch(getTotalEconomySlice());
  }, [dispatch]);

  const handleShowTables = () => {
    setIsTablesShown(true);
  };

  const handleShowChart = () => {
    setIsTablesShown(false);
  };

  const handleRefresh = () => {
    dispatch(postCallUpdateSlice());
  };

  return (
    <div className="page">
      <button className="refresh-button" onClick={handleRefresh}>
        {t("refresh")}
      </button>
      <div className="widget-region">
        <WidgetComponent amount={totalEconomy ?? 0} />
      </div>

      <div className="tabs">
        <button
          className={isTablesShown ? "active" : ""}
          onClick={handleShowTables}
        >
          <h1>{t("members")}:</h1>
        </button>
        <button
          className={!isTablesShown ? "active" : ""}
          onClick={handleShowChart}
        >
          <h1>{t("accesses")}:</h1>
        </button>
      </div>

      <div className="tab-content">
        {isTablesShown ? (
          <div>
            <div className="customers table-content">
              <div className="header">{t("top-customers")}</div>
              <TableComponent
                data={topCustomers}
                configs={ContractSumTableConfigs}
              />
            </div>

            <div className="suppliers table-content">
              <div className="header">{t("top-suppliers")}</div>
              <TableComponent
                data={topSuppliers}
                configs={ContractSumTableConfigs}
              />
            </div>
          </div>
        ) : (
          <div className="charts">
            <div>
              <h3>{t("top-customers")}</h3>
              <ChartComponent data={topCustomers} xAxis="name" yAxis="amount" />
            </div>

            <div>
              <h3>{t("top-suppliers")}</h3>
              <ChartComponent data={topSuppliers} xAxis="name" yAxis="amount" />
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default OverviewPage;
