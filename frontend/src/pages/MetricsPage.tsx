import { useCallback, useEffect, useState } from "react";
import {
    CartesianGrid,
    Legend,
    Line,
    LineChart,
    ResponsiveContainer,
    Tooltip,
    XAxis,
    YAxis,
} from "recharts";
import { getTimeSeries } from "../api/metricsApi";
import type { TimeSeriesPoint } from "../types";

export default function MetricsPage() {
    const [data, setData] = useState<TimeSeriesPoint[]>([]);
    const [sourceId, setSourceId] = useState(1);
    const [metricName, setMetricName] = useState("cpu_usage");
    const [intervalValue, setIntervalValue] = useState("5 minutes");
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    const load = useCallback(async () => {
        try {
            const to = new Date().toISOString();
            const from = new Date(
                Date.now() - 6 * 60 * 60 * 1000
            ).toISOString();

            const result = await getTimeSeries({
                sourceId,
                metricName,
                from,
                to,
                interval: intervalValue,
            });

            setData(result);
            setError("");
        } catch (exception) {
            console.error("Failed to load metrics:", exception);
            setError("Не вдалося завантажити метрики.");
        } finally {
            setLoading(false);
        }
    }, [sourceId, metricName, intervalValue]);

    useEffect(() => {
        const initialLoad = setTimeout(load, 0);

        const refreshInterval = setInterval(load, 10000);

        return () => {
            clearTimeout(initialLoad);
            clearInterval(refreshInterval);
        };
    }, [load]);

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <h1 className="text-2xl font-bold text-slate-900">Метрики</h1>

                <span className="text-xs text-slate-500">
          Оновлюється кожні 10 секунд
        </span>
            </div>

            {error && (
                <div className="rounded-lg bg-red-50 p-4 text-sm text-red-700">
                    {error}
                </div>
            )}

            <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
                <div>
                    <label className="mb-1 block text-sm font-medium text-slate-700">
                        Джерело
                    </label>

                    <select
                        value={sourceId}
                        onChange={(event) => {
                            const newSourceId = Number(event.target.value);

                            setSourceId(newSourceId);

                            if (newSourceId === 2) {
                                setMetricName("temperature");
                            } else {
                                setMetricName("cpu_usage");
                            }
                        }}
                        className="w-full rounded-lg border border-slate-300 px-3 py-2"
                    >
                        <option value={1}>Web Server 1</option>
                        <option value={2}>IoT Temperature Sensor</option>
                        <option value={3}>Payment Service</option>
                    </select>
                </div>

                <div>
                    <label className="mb-1 block text-sm font-medium text-slate-700">
                        Метрика
                    </label>

                    <select
                        value={metricName}
                        onChange={(event) => setMetricName(event.target.value)}
                        className="w-full rounded-lg border border-slate-300 px-3 py-2"
                    >
                        <option value="cpu_usage">CPU Usage</option>
                        <option value="temperature">Temperature</option>
                    </select>
                </div>

                <div>
                    <label className="mb-1 block text-sm font-medium text-slate-700">
                        Інтервал
                    </label>

                    <select
                        value={intervalValue}
                        onChange={(event) => setIntervalValue(event.target.value)}
                        className="w-full rounded-lg border border-slate-300 px-3 py-2"
                    >
                        <option value="1 minute">1 хвилина</option>
                        <option value="5 minutes">5 хвилин</option>
                        <option value="15 minutes">15 хвилин</option>
                        <option value="1 hour">1 година</option>
                    </select>
                </div>
            </div>

            <div className="rounded-xl bg-white p-6 shadow">
                {loading ? (
                    <p className="text-sm text-slate-500">Завантаження...</p>
                ) : (
                    <div className="h-96">
                        <ResponsiveContainer width="100%" height="100%">
                            <LineChart data={data}>
                                <CartesianGrid strokeDasharray="3 3" />
                                <XAxis dataKey="time" />
                                <YAxis />
                                <Tooltip />
                                <Legend />
                                <Line
                                    type="monotone"
                                    dataKey="value"
                                    stroke="#3b82f6"
                                    strokeWidth={2}
                                    dot={false}
                                    name="Значення"
                                />
                            </LineChart>
                        </ResponsiveContainer>
                    </div>
                )}
            </div>

            {data.length === 0 && !loading && (
                <p className="text-sm text-slate-500">
                    Для вибраного джерела і метрики даних ще немає.
                </p>
            )}
        </div>
    );
}