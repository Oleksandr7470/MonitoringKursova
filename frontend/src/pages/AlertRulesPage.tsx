import { useCallback, useEffect, useState } from "react";
import {
    createAlertRule,
    getAlertRules,
} from "../api/alertsApi";
import { useAuth } from "../context/AuthContext";
import { canCreateAlertRule } from "../utils/roles";
import type { AlertRuleResponse } from "../types";

export default function AlertRulesPage() {
    const [rules, setRules] = useState<AlertRuleResponse[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [success, setSuccess] = useState("");

    const [name, setName] = useState("");
    const [sourceId, setSourceId] = useState(1);
    const [metricName, setMetricName] = useState("cpu_usage");
    const [operator, setOperator] = useState(">");
    const [threshold, setThreshold] = useState(85);
    const [timeWindowMinutes, setTimeWindowMinutes] = useState(5);
    const [severity, setSeverity] = useState(3);

    const { user } = useAuth();
    const allowed = canCreateAlertRule(user?.role);

    const load = useCallback(async () => {
        try {
            const data = await getAlertRules();
            setRules(data);
            setError("");
        } catch (exception) {
            console.error("Failed to load alert rules:", exception);
            setError("Не вдалося завантажити правила алертів.");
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

    const handleSubmit = async (event: React.FormEvent) => {
        event.preventDefault();
        setError("");
        setSuccess("");

        try {
            await createAlertRule({
                name,
                sourceId,
                metricName,
                operator,
                threshold,
                timeWindowMinutes,
                severity,
            });

            setSuccess("Правило алерту створено.");
            setName("");
            await load();
        } catch (exception) {
            console.error("Failed to create alert rule:", exception);
            setError("Не вдалося створити правило алерту.");
        }
    };

    return (
        <div className="space-y-6">
            <h1 className="text-2xl font-bold text-slate-900">
                Правила алертів
            </h1>

            {error && (
                <div className="rounded-lg bg-red-50 p-4 text-sm text-red-700">
                    {error}
                </div>
            )}

            {success && (
                <div className="rounded-lg bg-green-50 p-4 text-sm text-green-700">
                    {success}
                </div>
            )}

            {allowed && (
                <div className="rounded-xl bg-white p-6 shadow">
                    <h2 className="mb-4 text-lg font-semibold text-slate-900">
                        Створити правило
                    </h2>

                    <form onSubmit={handleSubmit} className="space-y-4">
                        <div>
                            <label className="mb-1 block text-sm font-medium text-slate-700">
                                Назва правила
                            </label>

                            <input
                                value={name}
                                onChange={(event) => setName(event.target.value)}
                                className="w-full rounded-lg border border-slate-300 px-3 py-2"
                                required
                            />
                        </div>

                        <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                            <div>
                                <label className="mb-1 block text-sm font-medium text-slate-700">
                                    Джерело
                                </label>

                                <select
                                    value={sourceId}
                                    onChange={(event) =>
                                        setSourceId(Number(event.target.value))
                                    }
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
                        </div>

                        <div className="grid grid-cols-1 gap-4 sm:grid-cols-3">
                            <div>
                                <label className="mb-1 block text-sm font-medium text-slate-700">
                                    Оператор
                                </label>

                                <select
                                    value={operator}
                                    onChange={(event) => setOperator(event.target.value)}
                                    className="w-full rounded-lg border border-slate-300 px-3 py-2"
                                >
                                    <option value=">">&gt;</option>
                                    <option value="<">&lt;</option>
                                    <option value=">=">&ge;</option>
                                    <option value="<=">&le;</option>
                                    <option value="=">=</option>
                                </select>
                            </div>

                            <div>
                                <label className="mb-1 block text-sm font-medium text-slate-700">
                                    Порогове значення
                                </label>

                                <input
                                    type="number"
                                    step="0.01"
                                    value={threshold}
                                    onChange={(event) =>
                                        setThreshold(Number(event.target.value))
                                    }
                                    className="w-full rounded-lg border border-slate-300 px-3 py-2"
                                    required
                                />
                            </div>

                            <div>
                                <label className="mb-1 block text-sm font-medium text-slate-700">
                                    Вікно, хвилин
                                </label>

                                <input
                                    type="number"
                                    min={1}
                                    value={timeWindowMinutes}
                                    onChange={(event) =>
                                        setTimeWindowMinutes(Number(event.target.value))
                                    }
                                    className="w-full rounded-lg border border-slate-300 px-3 py-2"
                                    required
                                />
                            </div>
                        </div>

                        <div>
                            <label className="mb-1 block text-sm font-medium text-slate-700">
                                Рівень важливості
                            </label>

                            <select
                                value={severity}
                                onChange={(event) => setSeverity(Number(event.target.value))}
                                className="w-full rounded-lg border border-slate-300 px-3 py-2"
                            >
                                <option value={1}>Інформація</option>
                                <option value={2}>Попередження</option>
                                <option value={3}>Помилка</option>
                                <option value={4}>Критична</option>
                            </select>
                        </div>

                        <button
                            type="submit"
                            className="rounded-lg bg-blue-600 px-4 py-2 font-medium text-white hover:bg-blue-700"
                        >
                            Створити правило
                        </button>
                    </form>
                </div>
            )}

            <div className="rounded-xl bg-white p-6 shadow">
                <h2 className="mb-4 text-lg font-semibold text-slate-900">
                    Існуючі правила
                </h2>

                {loading ? (
                    <p className="text-sm text-slate-500">Завантаження...</p>
                ) : (
                    <div className="space-y-4">
                        {rules.map((rule) => (
                            <div
                                key={rule.id}
                                className="rounded-lg border border-slate-200 p-4"
                            >
                                <h3 className="font-semibold text-slate-900">
                                    {rule.name}
                                </h3>

                                <p className="mt-1 text-sm text-slate-600">
                                    {rule.sourceName ?? "Усі джерела"}:{" "}
                                    {rule.metricName} {rule.operator} {rule.threshold} за{" "}
                                    {rule.timeWindowMinutes} хвилин
                                </p>

                                <p className="mt-1 text-xs text-slate-500">
                                    Рівень: {rule.severity} | Статус:{" "}
                                    {rule.isActive ? "Активне" : "Неактивне"}
                                </p>
                            </div>
                        ))}
                    </div>
                )}
            </div>
        </div>
    );
}