import {
  Bar,
  BarChart,
  CartesianGrid,
  ResponsiveContainer,
  XAxis,
  YAxis,
} from "recharts";
import type { ChartComponentInputs } from "../componentTypes";

function ChartComponent<T>(inputs: ChartComponentInputs<T>) {
  return (
    <div className="chart">
      <ResponsiveContainer width="100%" height={300}>
        <BarChart data={inputs.data}>
          <CartesianGrid strokeDasharray="7 7" />
          <XAxis dataKey={String(inputs.xAxis)} />
          <YAxis dataKey={String(inputs.yAxis)} />
          <Bar dataKey="sum" fill="#2020b2" />
        </BarChart>
      </ResponsiveContainer>
    </div>
  );
}

export default ChartComponent;
