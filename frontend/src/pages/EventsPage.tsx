import { useCallback, useEffect, useState } from "react";
import { getEvents } from "../api/eventsApi";
import type { EventResponse } from "../types";

const severityColors: Record<number, string> = {
    1: "bg-green-100 text-green-800",
    2: "bg-yellow-100 text-yellow-800",
    3: "bg-orange-100 text-orange-800",
    4: "bg-red-100 text-red-800",
};

const severityNames: Record<number, string> = {
    1: "Інформація",
    2: "Попередження",
    3: "Помилка",
    4: "Критична",
};

export default function EventsPage() {
    const [events, setEvents] = useState<EventResponse[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [page, setPage] = useState(1);
    const [totalCount, setTotalCount] = useState(0);

    const load = useCallback(async () => {
        try {
            const response = await getEvents({
                page,
                pageSize: 20,
            });

            setEvents(response.items);
            setTotalCount(response.totalCount);
            setError("");
        } catch (exception) {
            console.error("Failed to load events:", exception);
            setError("Не вдалося завантажити події.");
        } finally {
            setLoading(false);
        }
    }, [page]);

    useEffect(() => {
        const initialLoad = setTimeout(load, 0);

        const refreshInterval = setInterval(load, 10000);

        return () => {
            clearTimeout(initialLoad);
            clearInterval(refreshInterval);
        };
    }, [load]);

    const totalPages = Math.max(1, Math.ceil(totalCount / 20));

    return (
        <div className="space-y-6">
            <div className="flex items-center justify-between">
                <h1 className="text-2xl font-bold text-slate-900">Події</h1>

                <span className="text-xs text-slate-500">
          Оновлюється кожні 10 секунд
        </span>
            </div>

            {error && (
                <div className="rounded-lg bg-red-50 p-4 text-sm text-red-700">
                    {error}
                </div>
            )}

            <div className="overflow-hidden rounded-xl bg-white shadow">
                <table className="min-w-full divide-y divide-slate-200">
                    <thead className="bg-slate-50">
                    <tr>
                        <th className="px-6 py-3 text-left text-xs font-medium text-slate-500">
                            Час
                        </th>

                        <th className="px-6 py-3 text-left text-xs font-medium text-slate-500">
                            Джерело
                        </th>

                        <th className="px-6 py-3 text-left text-xs font-medium text-slate-500">
                            Тип
                        </th>

                        <th className="px-6 py-3 text-left text-xs font-medium text-slate-500">
                            Важливість
                        </th>

                        <th className="px-6 py-3 text-left text-xs font-medium text-slate-500">
                            Повідомлення
                        </th>
                    </tr>
                    </thead>

                    <tbody className="divide-y divide-slate-200">
                    {events.map((event) => (
                        <tr
                            key={`${event.eventId}-${event.occurredAt}`}
                            className="hover:bg-slate-50"
                        >
                            <td className="px-6 py-4 text-sm text-slate-600">
                                {new Date(event.occurredAt).toLocaleString("uk-UA")}
                            </td>

                            <td className="px-6 py-4 text-sm font-medium text-slate-900">
                                {event.sourceName}
                            </td>

                            <td className="px-6 py-4 text-sm text-slate-600">
                                {event.eventTypeName}
                            </td>

                            <td className="px-6 py-4">
                  <span
                      className={`rounded-full px-2 py-1 text-xs font-medium ${
                          severityColors[event.severity] ??
                          "bg-slate-100 text-slate-800"
                      }`}
                  >
                    {severityNames[event.severity] ?? event.severity}
                  </span>
                            </td>

                            <td className="px-6 py-4 text-sm text-slate-600">
                                {event.message}
                            </td>
                        </tr>
                    ))}
                    </tbody>
                </table>

                {events.length === 0 && !loading && (
                    <p className="p-6 text-sm text-slate-500">
                        Подій ще немає.
                    </p>
                )}
            </div>

            <div className="flex items-center justify-between">
                <button
                    onClick={() => setPage((value) => Math.max(1, value - 1))}
                    disabled={page === 1}
                    className="rounded-lg bg-white px-4 py-2 text-sm shadow disabled:opacity-50"
                >
                    Попередня
                </button>

                <span className="text-sm text-slate-600">
          Сторінка {page} з {totalPages}
        </span>

                <button
                    onClick={() => setPage((value) => value + 1)}
                    disabled={page >= totalPages}
                    className="rounded-lg bg-white px-4 py-2 text-sm shadow disabled:opacity-50"
                >
                    Наступна
                </button>
            </div>

            {loading && (
                <p className="text-sm text-slate-500">Завантаження...</p>
            )}
        </div>
    );
}