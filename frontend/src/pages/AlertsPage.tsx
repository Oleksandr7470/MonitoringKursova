import { useCallback, useEffect, useState } from "react";
import { getAlerts, resolveAlert } from "../api/alertsApi";
import { useAuth } from "../context/AuthContext";
import { canResolveAlert } from "../utils/roles";
import type { AlertResponse } from "../types";

export default function AlertsPage() {
    const [alerts, setAlerts] = useState<AlertResponse[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const {user} = useAuth();
    const load = useCallback(async () => {
        try {
            const data = await getAlerts();
            setAlerts(data);
            setError("");
        } catch (exception) {
            console.error("Failed to load alerts:", exception);
            setError("Не вдалося завантажити алерти.");
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        const initialLoad = setTimeout(load, 0);

        const refreshInterval = setInterval(load, 10000);

        return () => {
            clearTimeout(initialLoad);
            clearInterval(refreshInterval);
        };
    }, [load]);

    const handleResolve = async (id: number) => {
        try {
            await resolveAlert(id);
            await load();
        } catch (exception) {
            console.error("Failed to resolve alert:", exception);
            setError("Не вдалося вирішити алерт.");
        }
    };

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <h1 className="text-2xl font-bold text-slate-900">Алерти</h1>

                <span className="text-xs text-slate-500">
          Оновлюється кожні 10 секунд
        </span>
            </div>

            {error && (
                <div className="rounded-lg bg-red-50 p-4 text-sm text-red-700">
                    {error}
                </div>
            )}

            {loading && (
                <p className="text-sm text-slate-500">Завантаження...</p>
            )}

            <div className="space-y-4">
                {alerts.map((alert) => (
                    <div
                        key={alert.id}
                        className="rounded-xl bg-white p-6 shadow"
                    >
                        <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                            <div>
                                <div className="flex items-center gap-3">
                                    <h2 className="font-semibold text-slate-900">
                                        {alert.ruleName}
                                    </h2>

                                    <span
                                        className={`rounded-full px-3 py-1 text-xs font-medium ${
                                            alert.severity >= 3
                                                ? "bg-red-100 text-red-700"
                                                : "bg-amber-100 text-amber-700"
                                        }`}
                                    >
                    Рівень {alert.severity}
                  </span>
                                </div>

                                <p className="mt-2 text-sm text-slate-600">
                                    {alert.message}
                                </p>

                                <p className="mt-2 text-xs text-slate-500">
                                    Час спрацювання:{" "}
                                    {new Date(alert.triggeredAt).toLocaleString("uk-UA")}
                                </p>

                                {alert.sourceName && (
                                    <p className="mt-1 text-xs text-slate-500">
                                        Джерело: {alert.sourceName}
                                    </p>
                                )}
                            </div>

                            <div className="flex flex-col items-start gap-3 sm:items-end">
                <span
                    className={`rounded-full px-3 py-1 text-xs font-medium ${
                        alert.status === "Open"
                            ? "bg-red-100 text-red-700"
                            : "bg-green-100 text-green-700"
                    }`}
                >
                  {alert.status === "Open" ? "Відкритий" : "Вирішений"}
                </span>

                                {alert.status === "Open" && canResolveAlert(user?.role) && (
                                    <button
                                        onClick={() => handleResolve(alert.id)}
                                        className="rounded-lg bg-blue-600 px-4 py-2 text-xs font-medium text-white hover:bg-blue-700"
                                    >
                                        Вирішити
                                    </button>
                                )}
                            </div>
                        </div>
                    </div>
                ))}
            </div>

            {!loading && alerts.length === 0 && (
                <p className="text-sm text-slate-500">
                    Алертів ще немає.
                </p>
            )}
        </div>
    );
}