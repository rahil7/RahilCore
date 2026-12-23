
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

export type UserLevelCode =
    (typeof UserLevel)[keyof typeof UserLevel];

export function hasLevel(
    userLevel: string | undefined,
    allowedLevels: readonly UserLevelCode[],
): boolean {
    if (!userLevel) return false;

    return allowedLevels.includes(userLevel as UserLevelCode);
}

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
