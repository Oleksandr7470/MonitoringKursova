import { useCallback, useEffect, useState } from "react";
import { useAuth } from "../context/AuthContext";
import { canCloseIncident } from "../utils/roles";
import {
    getIncidents,
    updateIncidentStatus,
} from "../api/incidentsApi";
import type { Incident } from "../types";

export default function IncidentsPage() {
    const [incidents, setIncidents] = useState<Incident[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const { user } = useAuth();

    const load = useCallback(async () => {
        try {
            const data = await getIncidents();
            setIncidents(data);
            setError("");
        } catch (exception) {
            console.error("Failed to load incidents:", exception);
            setError("Не вдалося завантажити інциденти.");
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

    const handleClose = async (id: number) => {
        try {
            await updateIncidentStatus(id, "Closed");
            await load();
        } catch (exception) {
            console.error("Failed to close incident:", exception);
            setError("Не вдалося закрити інцидент.");
        }
    };

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <h1 className="text-2xl font-bold text-slate-900">
                    Інциденти
                </h1>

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
                {incidents.map((incident) => (
                    <div
                        key={incident.id}
                        className="rounded-xl bg-white p-6 shadow"
                    >
                        <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:justify-between">
                            <div>
                                <h2 className="font-semibold text-slate-900">
                                    {incident.title}
                                </h2>

                                <p className="mt-1 text-sm text-slate-600">
                                    {incident.description}
                                </p>

                                <p className="mt-2 text-xs text-slate-500">
                                    Створено:{" "}
                                    {new Date(incident.createdAt).toLocaleString("uk-UA")}
                                </p>

                                {incident.assigneeName && (
                                    <p className="mt-1 text-xs text-slate-500">
                                        Відповідальний: {incident.assigneeName}
                                    </p>
                                )}

                                {incident.closedAt && (
                                    <p className="mt-1 text-xs text-green-600">
                                        Закрито:{" "}
                                        {new Date(incident.closedAt).toLocaleString("uk-UA")}
                                    </p>
                                )}
                            </div>

                            <div className="flex flex-col items-start gap-3 sm:items-end">
                <span
                    className={`rounded-full px-3 py-1 text-xs font-medium ${
                        incident.status === "Open"
                            ? "bg-red-100 text-red-700"
                            : "bg-green-100 text-green-700"
                    }`}
                >
                  {incident.status === "Open" ? "Відкритий" : "Закритий"}
                </span>

                                {incident.status === "Open" &&
                                    canCloseIncident(user?.role) && (
                                        <button
                                            onClick={() => handleClose(incident.id)}
                                            className="rounded-lg bg-blue-600 px-4 py-2 text-xs font-medium text-white hover:bg-blue-700"
                                        >
                                            Закрити
                                        </button>
                                    )}
                            </div>
                        </div>
                    </div>
                ))}
            </div>

            {!loading && incidents.length === 0 && (
                <p className="text-sm text-slate-500">
                    Інцидентів ще немає.
                </p>
            )}
        </div>
    );
}