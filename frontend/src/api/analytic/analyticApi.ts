import apiPath from "../concatenation";
import requests from "../requests";

export const commentApi = {
  getTopCustomers: (count: number) =>
    requests.get(`${apiPath.analytic}TopCustomers/${count}`),
  getTopSuppliers: (count: number) =>
    requests.get(`${apiPath.analytic}TopSuppliers/${count}`),
  getTotalEconomy: () => requests.get(`${apiPath.analytic}SavedMoney`),
  post: () => requests.post(`${apiPath.analytic}Update`, {}),
};

export default commentApi;
