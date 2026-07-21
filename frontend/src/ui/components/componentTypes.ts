export interface ChartComponentInputs<T> {
  data: T[];
  xAxis: keyof T;
  yAxis: keyof T;
}
