export const getBaseUrl = () => {
  const BASE_URL = import.meta.env.VITE_PROZZORO_API_URL;
  return BASE_URL ?? "http://localhost:5064/";
};
