import { Navigate, Route, Routes } from "react-router-dom";
import { AuthProvider, useAuth } from "./context/AuthContext";
import Layout from "./components/Layout";
import LoginPage from "./pages/LoginPage";
import DashboardPage from "./pages/DashboardPage";
import EventsPage from "./pages/EventsPage";
import MetricsPage from "./pages/MetricsPage";
import AlertsPage from "./pages/AlertsPage";
import IncidentsPage from "./pages/IncidentsPage";
import AdminPage from "./pages/AdminPage.tsx";
import AlertRulesPage from "./pages/AlertRulesPage.tsx";

function ProtectedRoute({ children }: { children: React.ReactNode }) {
    const { token } = useAuth();

    if (!token) {
        return <Navigate to="/login" replace />;
    }

    return <>{children}</>;
}

export default function App() {
    return (
        <AuthProvider>
            <Routes>
                <Route path="/login" element={<LoginPage />} />

                <Route
                    path="/"
                    element={
                        <ProtectedRoute>
                            <Layout />
                        </ProtectedRoute>
                    }
                >
                    <Route index element={<DashboardPage />} />
                    <Route path="events" element={<EventsPage />} />
                    <Route path="metrics" element={<MetricsPage />} />
                    <Route path="alerts" element={<AlertsPage />} />
                    <Route path="incidents" element={<IncidentsPage />} />
                    <Route path="admin" element={<AdminPage />} />
                    <Route path="alert-rules" element={<AlertRulesPage />} />
                </Route>
            </Routes>
        </AuthProvider>
    );
}