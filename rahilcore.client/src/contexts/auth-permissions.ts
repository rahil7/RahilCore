
export const UserLevel = {
    SA: "SA",
    ADMIN_WARRANTY: "ADMIN_WARRANTY",

    SALES: "SALES",
    LEADER_SALES: "LEADER_SALES",
    KADIV_SALES: "KADIV_SALES",

    CLAIM: "CLAIM",
    LEADER_CLAIM: "LEADER_CLAIM",
    KADIV_CLAIM: "KADIV_CLAIM",

    INSPECTOR: "INSPECTOR",
    LEADER_INSPECTOR: "LEADER_INSPECTOR",
    KADIV_INSPECTOR: "KADIV_INSPECTOR",

    KADIV_OPERATIONAL: "KADIV_OPERATIONAL",
} as const;

export type UserLevelCode = (typeof UserLevel)[keyof typeof UserLevel];

export function hasLevel(
    userLevel: string | undefined,
    allowedLevels: readonly UserLevelCode[],
): boolean {
    if (!userLevel) return false;

    return allowedLevels.includes(userLevel as UserLevelCode);
}

export const defaultRoute = "/dashboard";

export const routePermissions = {
    "/dashboard": [
        UserLevel.SA,
        UserLevel.ADMIN_WARRANTY,
        UserLevel.SALES,
        UserLevel.LEADER_SALES,
        UserLevel.KADIV_SALES,
        UserLevel.CLAIM,
        UserLevel.LEADER_CLAIM,
        UserLevel.KADIV_CLAIM,
        UserLevel.INSPECTOR,
        UserLevel.LEADER_INSPECTOR,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL,
    ],

    "/customers": [
        UserLevel.SA,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL,
    ],

    "/leasing": [
        UserLevel.SA,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL,
    ],

    "/orders": [
        UserLevel.SA,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL,
    ],

    "/inspections": [
        UserLevel.SA,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL,
        UserLevel.LEADER_INSPECTOR,
        UserLevel.KADIV_SALES,
    ],

    "/reports": [
        UserLevel.SA,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL,
    ],

    "/masters": [
        UserLevel.SA,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL,
    ],

    "/users": [
        UserLevel.SA,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL,
    ],
} as const;

export function isInspectorScorer(
    userLevel: string | undefined,
): boolean {
    return hasLevel(userLevel, [
        UserLevel.SA,
        UserLevel.LEADER_INSPECTOR,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL
    ]);
}

export function canApproveScoring(
    userLevel: string | undefined,
): boolean {
    return hasLevel(userLevel, [
        UserLevel.SA,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL
    ]);
}

export function canSendReport(
    userLevel: string | undefined,
): boolean {
    return hasLevel(userLevel, [
        UserLevel.SA,
        UserLevel.KADIV_INSPECTOR,
        UserLevel.KADIV_OPERATIONAL
    ]);
}