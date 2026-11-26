import { useCallback, useEffect, useState } from "react";
import {
    Bar,
    BarChart,
    CartesianGrid,
    Legend,
    ResponsiveContainer,
    Tooltip,
    XAxis,
    YAxis,
} from "recharts";
import { getEventsByHour, getOverview } from "../api/dashboardApi";
import StatCard from "../components/StatCard";
import type {
    DashboardOverview,
    EventsByHour,
} from "../types";

export default function DashboardPage() {
    const [overview, setOverview] = useState<DashboardOverview | null>(null);
    const [events, setEvents] = useState<EventsByHour[]>([]);
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(true);

    const loadData = useCallback(async () => {
        try {
            const to = new Date().toISOString();
            const from = new Date(
                Date.now() - 24 * 60 * 60 * 1000
            ).toISOString();

            const [overviewData, eventsData] = await Promise.all([
                getOverview(),
                getEventsByHour(from, to),
            ]);

            setOverview(overviewData);
            setEvents(eventsData);
            setError("");
        } catch (exception) {
            console.error("Dashboard loading error:", exception);
            setError("Не вдалося завантажити дані дашборда.");
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        const initialLoad = setTimeout(loadData, 0);

        const refreshInterval = setInterval(loadData, 10000);

        return () => {
            clearTimeout(initialLoad);
            clearInterval(refreshInterval);
        };
    }, [loadData]);

    if (error) {
        return (
            <div className="rounded-lg bg-red-50 p-4 text-sm text-red-700">
                {error}
            </div>
        );
    }

    if (loading && !overview) {
        return <p className="text-slate-500">Завантаження даних...</p>;
    }

    if (!overview) {
        return null;
    }

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <h1 className="text-2xl font-bold text-slate-900">
                    Дашборд моніторингу
                </h1>

                <span className="text-xs text-slate-500">
          Оновлюється кожні 10 секунд
        </span>
            </div>

            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
                <StatCard
                    title="Подій за 24 години"
                    value={overview.totalEvents}
                    subtitle="Загальна кількість подій"
                    color="bg-blue-500"
                />

                <StatCard
                    title="Критичні події"
                    value={overview.criticalEvents}
                    subtitle="Події з рівнем 3 і вище"
                    color="bg-red-500"
                />

                <StatCard
                    title="Відкриті алерти"
                    value={overview.openAlerts}
                    subtitle="Алерти, що потребують реакції"
                    color="bg-amber-500"
                />

                <StatCard
                    title="Відкриті інциденти"
                    value={overview.openIncidents}
                    subtitle="Активні інциденти"
                    color="bg-purple-500"
                />
            </div>

            <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
                <StatCard
                    title="Активні джерела"
                    value={overview.activeSources}
                    subtitle="Джерела подій у системі"
                    color="bg-green-500"
                />

                <StatCard
                    title="Середнє CPU"
                    value={`${overview.averageCpuUsage.toFixed(2)}%`}
                    subtitle="За останні 24 години"
                    color="bg-indigo-500"
                />

                <StatCard
                    title="Середня температура"
                    value={`${overview.averageTemperature.toFixed(2)}°C`}
                    subtitle="За останні 24 години"
                    color="bg-cyan-500"
                />
            </div>

            <div className="rounded-xl bg-white p-6 shadow">
                <h2 className="mb-4 text-lg font-semibold text-slate-900">
                    Кількість подій за годину
                </h2>

                <div className="h-80">
                    <ResponsiveContainer width="100%" height="100%">
                        <BarChart data={events}>
                            <CartesianGrid strokeDasharray="3 3" />
                            <XAxis dataKey="hour" />
                            <YAxis />
                            <Tooltip />
                            <Legend />
                            <Bar
                                dataKey="eventCount"
                                fill="#3b82f6"
                                name="Події"
                            />
                            <Bar
                                dataKey="criticalCount"
                                fill="#ef4444"
                                name="Критичні"
                            />
                        </BarChart>
                    </ResponsiveContainer>
                </div>
            </div>
        </div>
    );
}