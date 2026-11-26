import api from "./axiosClient";
import type {
    EventResponse,
    PagedResponse,
} from "../types";

export const getEvents = async (params: Record<string, unknown>) => {
    const response = await api.get<PagedResponse<EventResponse>>(
        "/events",
        { params }
    );

    return response.data;
};

export const createEvent = async (payload: {
    sourceId: number;
    eventTypeId: number;
    severity: number;
    message?: string;
    payload?: string;
}) => {
    const response = await api.post<EventResponse>("/events", payload);
    return response.data;
};