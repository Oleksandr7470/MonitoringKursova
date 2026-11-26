import { useEffect, useState } from "react";
import api from "../api/axiosClient";
import { useAuth } from "../context/AuthContext";
import { isAdmin } from "../utils/roles";
import type { User } from "../types";

export default function AdminPage() {
    const [users, setUsers] = useState<User[]>([]);
    const [error, setError] = useState("");
    const { user } = useAuth();

    const allowed = isAdmin(user?.role);

    useEffect(() => {
        if (!allowed) {
            return;
        }

        const load = async () => {
            try {
                const response = await api.get<User[]>("/admin/users");
                setUsers(response.data);
            } catch (exception) {
                console.error("Failed to load users:", exception);
                setError("Не вдалося завантажити користувачів.");
            }
        };

        const initialLoad = setTimeout(load, 0);

        return () => clearTimeout(initialLoad);
    }, [allowed]);

    if (!allowed) {
        return (
            <div className="rounded-lg bg-red-50 p-4 text-sm text-red-700">
                Доступ дозволено лише адміністратору.
            </div>
        );
    }

    if (error) {
        return (
            <div className="rounded-lg bg-red-50 p-4 text-sm text-red-700">
                {error}
            </div>
        );
    }

    return (
        <div className="space-y-6">
            <h1 className="text-2xl font-bold text-slate-900">
                Адміністрування
            </h1>

            <div className="overflow-hidden rounded-xl bg-white shadow">
                <table className="min-w-full divide-y divide-slate-200">
                    <thead className="bg-slate-50">
                    <tr>
                        <th className="px-6 py-3 text-left text-xs font-medium text-slate-500">
                            Email
                        </th>

                        <th className="px-6 py-3 text-left text-xs font-medium text-slate-500">
                            Ім’я
                        </th>

                        <th className="px-6 py-3 text-left text-xs font-medium text-slate-500">
                            Роль
                        </th>
                    </tr>
                    </thead>

                    <tbody className="divide-y divide-slate-200">
                    {users.map((item) => (
                        <tr key={item.email}>
                            <td className="px-6 py-4 text-sm text-slate-600">
                                {item.email}
                            </td>

                            <td className="px-6 py-4 text-sm font-medium text-slate-900">
                                {item.fullName}
                            </td>

                            <td className="px-6 py-4 text-sm text-slate-600">
                                {item.role}
                            </td>
                        </tr>
                    ))}
                    </tbody>
                </table>

                {users.length === 0 && (
                    <p className="p-6 text-sm text-slate-500">
                        Користувачів не знайдено.
                    </p>
                )}
            </div>
        </div>
    );
}