import { configureStore } from "@reduxjs/toolkit";

import analyticsSlice from "./slices/analytics/analytics";

export const store = configureStore({
  reducer: {
    analyticsSlice,
  },
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
