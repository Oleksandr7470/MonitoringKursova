import { Link, Outlet, useNavigate } from "react-router-dom";
import { useAuth } from "../context/AuthContext";
import {canCreateAlertRule, isAdmin} from "../utils/roles";

const navigation = [
    { name: "Дашборд", to: "/" },
    { name: "Події", to: "/events" },
    { name: "Метрики", to: "/metrics" },
    { name: "Алерти", to: "/alerts" },
    { name: "Інциденти", to: "/incidents" },
];

export default function Layout() {
    const { user, logout } = useAuth();
    const navigate = useNavigate();

    return (
        <div className="min-h-screen bg-slate-100">
            <header className="bg-white shadow">
                <div className="mx-auto flex max-w-7xl items-center justify-between px-4 py-4">
                    <Link to="/" className="text-xl font-bold text-blue-600">
                        Event Monitoring
                    </Link>

                    <nav className="hidden gap-6 md:flex">
                        {navigation.map((item) => (
                            <Link
                                key={item.to}
                                to={item.to}
                                className="text-sm font-medium text-slate-600 hover:text-blue-600"
                            >
                                {item.name}
                            </Link>
                        ))}

                        {isAdmin(user?.role) && (
                            <Link
                                to="/admin"
                                className="text-sm font-medium text-slate-600 hover:text-blue-600"
                            >
                                Адміністрування
                            </Link>
                        )}

                        {canCreateAlertRule(user?.role) && (
                            <Link
                                to="/alert-rules"
                                className="text-sm font-medium text-slate-600 hover:text-blue-600"
                            >
                                Правила алертів
                            </Link>
                        )}
                    </nav>

                    <div className="flex items-center gap-4">
                        {user && (
                            <span className="hidden text-sm text-slate-600 md:block">
                {user.fullName} ({user.role})
              </span>
                        )}

                        <button
                            onClick={() => {
                                logout();
                                navigate("/login");
                            }}
                            className="rounded-lg bg-red-600 px-4 py-2 text-sm font-medium text-white hover:bg-red-700"
                        >
                            Вийти
                        </button>
                    </div>
                </div>
            </header>

            <main className="mx-auto max-w-7xl px-4 py-8">
                <Outlet />
            </main>
        </div>
    );
}