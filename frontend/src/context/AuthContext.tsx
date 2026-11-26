import {
    createContext,
    useContext,
    useState,
    type ReactNode,
} from "react";
import type { AuthResponse, User } from "../types";

type AuthContextType = {
    token: string | null;
    user: User | null;
    login: (response: AuthResponse) => void;
    logout: () => void;
};

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
    const [token, setToken] = useState<string | null>(
        localStorage.getItem("token")
    );

    const [user, setUser] = useState<User | null>(() => {
        const stored = localStorage.getItem("user");
        return stored ? JSON.parse(stored) : null;
    });

    const login = (response: AuthResponse) => {
        localStorage.setItem("token", response.token);

        const userData: User = {
            email: response.email,
            fullName: response.fullName,
            role: response.role,
        };

        localStorage.setItem("user", JSON.stringify(userData));
        setToken(response.token);
        setUser(userData);
    };

    const logout = () => {
        localStorage.removeItem("token");
        localStorage.removeItem("user");
        setToken(null);
        setUser(null);
    };

    return (
        <AuthContext.Provider value={{ token, user, login, logout }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const context = useContext(AuthContext);

    if (!context) {
        throw new Error(
            "useAuth має використовуватися всередині AuthProvider"
        );
    }

    return context;
}