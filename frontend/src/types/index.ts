export type AuthResponse = {
    token: string;
    email: string;
    fullName: string;
    role: string;
};

export type User = {
    email: string;
    fullName: string;
    role: string;
};

export type EventResponse = {
    eventId: number;
    occurredAt: string;
    sourceId: number;
    sourceName: string;
    eventTypeId: number;
    eventTypeName: string;
    severity: number;
    message: string | null;
    payload: string | null;
};

export type PagedResponse<T> = {
    items: T[];
    page: number;
    pageSize: number;
    totalCount: number;
};

export type TimeSeriesPoint = {
    time: string;
    value: number;
};

export type DashboardOverview = {
    totalEvents: number;
    criticalEvents: number;
    openAlerts: number;
    openIncidents: number;
    activeSources: number;
    averageCpuUsage: number;
    averageTemperature: number;
};

export type EventsByHour = {
    hour: string;
    eventCount: number;
    criticalCount: number;
};

export type AlertResponse = {
    id: number;
    alertRuleId: number;
    ruleName: string;
    sourceId: number | null;
    sourceName: string | null;
    message: string;
    severity: number;
    status: string;
    triggeredAt: string;
    resolvedAt: string | null;
};

export type AlertRuleResponse = {
    id: number;
    name: string;
    sourceId: number | null;
    sourceName: string | null;
    metricName: string | null;
    operator: string;
    threshold: number;
    timeWindowMinutes: number;
    severity: number;
    isActive: boolean;
};

export type Incident = {
    id: number;
    alertId: number | null;
    title: string;
    description: string | null;
    status: string;
    assignedTo: number | null;
    assigneeName: string | null;
    createdAt: string;
    closedAt: string | null;
};