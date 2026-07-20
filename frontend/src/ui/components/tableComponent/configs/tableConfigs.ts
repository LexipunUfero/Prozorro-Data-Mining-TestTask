import type { ContractSumData } from "../../../../shared/dataTypes";
import type { CellConfigs } from "../types";

export const ContractSumTableConfigs: CellConfigs<ContractSumData>[] = [
  {
    name: "name",
    key: "name",
    type: "text",
  },
  {
    name: "amount",
    key: "amount",
    type: "text",
  },
];
