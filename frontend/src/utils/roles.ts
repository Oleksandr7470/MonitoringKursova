export const hasRole = (
    userRole: string | null | undefined,
    allowedRoles: string[]
) => {
    if (!userRole) {
        return false;
    }

    return allowedRoles.includes(userRole);
};

export const isAdmin = (role: string | null | undefined) =>
    hasRole(role, ["Admin"]);

export const isOperator = (role: string | null | undefined) =>
    hasRole(role, ["Admin", "Operator"]);

export const isAnalyst = (role: string | null | undefined) =>
    hasRole(role, ["Admin", "Analyst"]);

export const canManageSources = (role: string | null | undefined) =>
    hasRole(role, ["Admin"]);

export const canCreateAlertRule = (role: string | null | undefined) =>
    hasRole(role, ["Admin", "Analyst"]);

export const canResolveAlert = (role: string | null | undefined) =>
    hasRole(role, ["Admin", "Operator"]);

export const canCloseIncident = (role: string | null | undefined) =>
    hasRole(role, ["Admin", "Operator"]);