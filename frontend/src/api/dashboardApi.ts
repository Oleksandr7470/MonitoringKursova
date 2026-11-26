import api from "./axiosClient";
import type {
    DashboardOverview,
    EventsByHour,
} from "../types";

export const getOverview = async () => {
    const response = await api.get<DashboardOverview>(
        "/dashboard/overview"
    );

    return response.data;
};

export const getEventsByHour = async (from: string, to: string) => {
    const response = await api.get<EventsByHour[]>(
        "/dashboard/events-by-hour",
        {
            params: { from, to },
        }
    );

    return response.data;
};