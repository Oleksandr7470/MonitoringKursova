import api from "./axiosClient";
import type { Incident } from "../types";

export const getIncidents = async () => {
    const response = await api.get<Incident[]>("/incidents");
    return response.data;
};

export const updateIncidentStatus = async (
    id: number,
    status: string
) => {
    await api.patch(`/incidents/${id}/status`, {
        status,
    });
};