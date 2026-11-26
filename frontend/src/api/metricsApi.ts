import api from "./axiosClient";
import type { TimeSeriesPoint } from "../types";

export const getTimeSeries = async (params: {
    sourceId: number;
    metricName: string;
    from: string;
    to: string;
    interval?: string;
}) => {
    const response = await api.get<TimeSeriesPoint[]>(
        "/metrics/timeseries",
        { params }
    );

    return response.data;
};