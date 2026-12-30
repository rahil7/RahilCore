import { Navigate, Outlet } from "react-router-dom";
import { useAuth } from "../contexts/useAuth";
import {
    defaultRoute,
    hasLevel,
    type UserLevelCode
} from "../contexts/auth-permissions";


interface ProtectedRouteProps {
    allowedLevels?: readonly UserLevelCode[];
}

export default function ProtectedRoute({
    allowedLevels,
}: ProtectedRouteProps) {
    const { isAuthenticated, isLoading, user } = useAuth();

    if (isLoading) {
        return (
            <div className="flex min-h-screen items-center justify-center">
                <p className="text-sm text-muted-foreground">
                    Memeriksa sesi...
                </p>
            </div>
        );
    }

    if (!isAuthenticated) {
        return <Navigate to="/login" replace />;
    }

    if (
        allowedLevels &&
        !hasLevel(user?.userLevel, allowedLevels)
    ) {
        return <Navigate to={defaultRoute} replace />;
    }

    return <Outlet />;
}