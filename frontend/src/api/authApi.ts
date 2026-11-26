import api from "./axiosClient";
import type { AuthResponse } from "../types";

export const login = async (email: string, password: string) => {
    const response = await api.post<AuthResponse>("/auth/login", {
        email,
        password,
    });

    return response.data;
};

export const register = async (
    email: string,
    password: string,
    fullName: string,
    role: string
) => {
    const response = await api.post<AuthResponse>("/auth/register", {
        email,
        password,
        fullName,
        role,
    });

    return response.data;
};