import { useEffect } from "react";
import { useAppDispatch, useAppSelector } from "../../redux/hooks";
import WidgetComponent from "../components/widget/widgetComponent";
import {
  getTopCustomersSlice,
  getTopSuppliersSlice,
  getTotalEconomySlice,
  type AnalyticState,
} from "../../redux/slices/analytics/analytics";
import TableComponent from "../components/tableComponent/table";
import { ContractSumTableConfigs } from "../components/tableComponent/configs/tableConfigs";

function OverviewPage() {
  const dispatch = useAppDispatch();

  const { totalEconomy, topCustomers, topSuppliers } =
    useAppSelector<AnalyticState>((state) => state.analyticsSlice);
  useEffect(() => {
    dispatch(getTopCustomersSlice(5));
    dispatch(getTopSuppliersSlice(5));
    dispatch(getTotalEconomySlice());
  }, [dispatch]);

  return (
    <div className="page">
      <div className="widget-region">
        <WidgetComponent amount={totalEconomy ?? 0} />
      </div>

      <div className="customers">
        <TableComponent data={topCustomers} configs={ContractSumTableConfigs} />
      </div>

      <div className="suppliers">
        <TableComponent data={topSuppliers} configs={ContractSumTableConfigs} />
      </div>
    </div>
  );
}

export default OverviewPage;
