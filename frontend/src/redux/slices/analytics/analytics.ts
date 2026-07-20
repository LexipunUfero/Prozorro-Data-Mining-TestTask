import { createSlice } from "@reduxjs/toolkit";
import analyticApi from "../../../api/analytic/analyticApi";
import thunkFactory from "../../thunkFactory";
import type { IState } from "../../types";
import type { ContractSumData } from "../../../shared/dataTypes";

export interface AnalyticState extends IState {
  topCustomers: ContractSumData[];
  topSuppliers: ContractSumData[];
  totalEconomy: number | undefined;
}

const initialState: AnalyticState = {
  loading: false,
  topCustomers: [],
  topSuppliers: [],
  totalEconomy: undefined,
};

const getTopCustomersReducer = thunkFactory<number, ContractSumData[]>(
  "analytic/GetTopCustomers",
  analyticApi.getTopCustomers,
);

const getTopSuppliersReducer = thunkFactory<number, ContractSumData[]>(
  "analytic/GetTopSuppliers",
  analyticApi.getTopSuppliers,
);

const getTotalEconomy = thunkFactory<void, number>(
  "analytic/GetTotalEconomy",
  analyticApi.getTotalEconomy,
);

const postReducer = thunkFactory<void, string>(
  "comment/PostCallUpdate",
  analyticApi.post,
);

const slice = createSlice({
  name: "comments",
  initialState: initialState,
  reducers: {},
  extraReducers: (builder) => {
    getTotalEconomy.extraReducers<AnalyticState>(builder, (state, response) => {
      state.totalEconomy = response.data;
    });
    getTopCustomersReducer.extraReducers<AnalyticState>(
      builder,
      (state, response) => {
        state.topCustomers = response.data;
      },
    );
    getTopSuppliersReducer.extraReducers<AnalyticState>(
      builder,
      (state, response) => {
        state.topSuppliers = response.data;
      },
    );

    postReducer.extraReducers<AnalyticState>(builder, () => {});
  },
});

export const getTopSuppliersSlice = getTopSuppliersReducer.thunk;
export const getTopCustomersSlice = getTopCustomersReducer.thunk;
export const getTotalEconomySlice = getTotalEconomy.thunk;
export const postCallUpdateSlice = postReducer.thunk;
export default slice.reducer;
