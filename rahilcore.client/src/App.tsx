
import { Navigate, Route, Routes } from "react-router-dom";
import { Toaster } from "./components/ui/sonner";

import Login from "./pages/Login";
import Dashboard from "./pages/Dashboard";
import AppLayout from "./layouts/AppLayout";
import ProtectedRoute from "./layouts/ProtectedRoute";

import CustomerList from "./pages/customers/CustomerList";
import CustomerDetail from "./pages/customers/CustomerDetail";
import { CustomerProvider } from "./contexts/customers/CustomerProvider";

import { OrderProvider } from "./contexts/orders/OrderProvider";
import { InspectionProvider } from "./contexts/inspections/InspectionProvider";

import Masters from "./pages/masters/Masters";
import OrderList from "./pages/orders/OrderList";
import Leasing from "./pages/leasings/Leasing";
import InspectionList from "./pages/inspections/InspectionList";
import Reports from "./pages/reports/Reports";
import UserList from "./pages/users/UserList";
import Profile from "./pages/profile/Profile";

import CreateOrder from "./pages/orders/OrderCreate";
import OrderDetail from "./pages/orders/detail/OrderDetail";
import InspectionDetail from "./pages/inspections/InspectionDetail";
import InspectionScoringPage from "./pages/inspections/scoring/InspectionScoringPage";

import { routePermissions } from "./contexts/auth-permissions";

export default function App() {
    return (
        <>
            <Toaster position="top-right" richColors />

            <Routes>
                <Route path="/login" element={<Login />} />

                <Route element={<ProtectedRoute />}>
                    <Route element={<AppLayout />}>

                        {/* Dashboard - All Levels */}
                        <Route
                            path="/dashboard"
                            element={<Dashboard />}
                        />

                        {/* Customers */}
                        <Route
                            element={
                                <ProtectedRoute
                                    allowedLevels={routePermissions["/customers"]}
                                />
                            }
                        >
                            <Route element={<CustomerProvider />}>
                                <Route
                                    path="/customers"
                                    element={<CustomerList />}
                                />
                                <Route
                                    path="/customers/:id"
                                    element={<CustomerDetail />}
                                />
                            </Route>
                        </Route>

                        {/* Leasing */}
                        <Route
                            element={
                                <ProtectedRoute
                                    allowedLevels={routePermissions["/leasing"]}
                                />
                            }
                        >
                            <Route
                                path="/leasing"
                                element={<Leasing />}
                            />
                        </Route>

                        {/* Orders */}
                        <Route
                            element={
                                <ProtectedRoute
                                    allowedLevels={routePermissions["/orders"]}
                                />
                            }
                        >
                            <Route element={<OrderProvider />}>
                                <Route
                                    path="/orders"
                                    element={<OrderList />}
                                />
                                <Route
                                    path="/orders/:id"
                                    element={<OrderDetail />}
                                />
                                <Route
                                    path="/orders/create"
                                    element={<CreateOrder />}
                                />
                            </Route>
                        </Route>

                        {/* Inspections */}
                        <Route
                            element={
                                <ProtectedRoute
                                    allowedLevels={routePermissions["/inspections"]}
                                />
                            }
                        >
                            <Route element={<InspectionProvider />}>
                                <Route
                                    path="/inspections"
                                    element={<InspectionList />}
                                />
                                <Route
                                    path="/inspections/:id"
                                    element={<InspectionDetail />}
                                />
                                <Route
                                    path="/inspections/:id/scoring"
                                    element={<InspectionScoringPage />}
                                />
                            </Route>
                        </Route>

                        {/* Reports */}
                        <Route
                            element={
                                <ProtectedRoute
                                    allowedLevels={routePermissions["/reports"]}
                                />
                            }
                        >
                            <Route
                                path="/reports"
                                element={<Reports />}
                            />
                        </Route>

                        {/* User Management */}
                        <Route
                            element={
                                <ProtectedRoute
                                    allowedLevels={routePermissions["/users"]}
                                />
                            }
                        >
                            <Route
                                path="/users"
                                element={<UserList />}
                            />
                        </Route>

                        {/* Masters */}
                        <Route
                            element={
                                <ProtectedRoute
                                    allowedLevels={routePermissions["/masters"]}
                                />
                            }
                        >
                            <Route
                                path="/masters"
                                element={<Masters />}
                            />
                        </Route>

                        {/* Profile - All Authenticated Users */}
                        <Route
                            path="/profile"
                            element={<Profile />}
                        />

                    </Route>
                </Route>

                <Route
                    path="*"
                    element={<Navigate to="/dashboard" replace />}
                />
            </Routes>
        </>
    );
}
