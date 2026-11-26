import api from "./axiosClient";
import type {
    AlertResponse,
    AlertRuleResponse,
} from "../types";

export const getAlerts = async () => {
    const response = await api.get<AlertResponse[]>("/alerts");
    return response.data;
};

export const getAlertRules = async () => {
    const response = await api.get<AlertRuleResponse[]>("/alerts/rules");
    return response.data;
};

export const createAlertRule = async (payload: {
    name: string;
    sourceId?: number | null;
    metricName?: string | null;
    operator: string;
    threshold: number;
    timeWindowMinutes: number;
    severity: number;
}) => {
    const response = await api.post<AlertRuleResponse>(
        "/alerts/rules",
        payload
    );

    return response.data;
};

export const resolveAlert = async (id: number) => {
    await api.patch(`/alerts/${id}/resolve`);
};