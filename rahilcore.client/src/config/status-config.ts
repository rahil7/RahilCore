export const InspectionStatus = {
    PENDING: 7,
    SUBMITTED: 8,
    UNDER_SCORING: 9,
    AWAITING_APPROVAL: 10,
    REJECTED: 11,
    APPROVED: 93,
    AWAITING_PHOTO: 100,
    REVISION: 121,
} as const;

export const inspectionStatusLabel: Record<number, string> = {
    [InspectionStatus.PENDING]: "Pending",
    [InspectionStatus.SUBMITTED]: "Submitted",
    [InspectionStatus.UNDER_SCORING]: "Under Scoring",
    [InspectionStatus.AWAITING_APPROVAL]: "Awaiting Approval",
    [InspectionStatus.REJECTED]: "Rejected",
    [InspectionStatus.APPROVED]: "Approved",
    [InspectionStatus.AWAITING_PHOTO]: "Awaiting Photo",
    [InspectionStatus.REVISION]: "Revision",
};

export const orderStatusConfig: Record<number, string> = {
    4: "bg-blue-50 text-blue-700 border-blue-200",       // ORDER_CREATED
    5: "bg-amber-50 text-amber-700 border-amber-200",    // AWAITING_ASSIGNMENT
    6: "bg-indigo-50 text-indigo-700 border-indigo-200", // INSPECTOR_ASSIGNED
    12: "bg-emerald-50 text-emerald-700 border-emerald-200", // COMPLETED
    13: "bg-red-50 text-red-700 border-red-200",         // CANCELLED
};

export const paymentStatusConfig: Record<number, string> = {
    14: "bg-amber-50 text-amber-700 border-amber-200", // UNPAID
    15: "bg-green-50 text-green-700 border-green-200", // PAID
    16: "bg-red-50 text-red-700 border-red-200",       // REJECTED
};

export const inspectionStatusConfig: Record<number, string> = {
    7: "bg-slate-100 text-slate-700 border-slate-200",       // PENDING
    100: "bg-cyan-50 text-cyan-700 border-cyan-200",         // AWAITING_PHOTO
    8: "bg-blue-50 text-blue-700 border-blue-200",           // SUBMITTED
    9: "bg-violet-50 text-violet-700 border-violet-200",     // UNDER_SCORING
    10: "bg-amber-50 text-amber-700 border-amber-200",       // AWAITING_APPROVAL
    11: "bg-rose-50 text-rose-700 border-rose-200",          // REJECTED
    93: "bg-green-50 text-green-700 border-green-200",       // APPROVED
    121: "bg-orange-50 text-orange-700 border-orange-200", // REVISION
};

export const inspectionItemBadgeConfig: Record<string, string> = {
    // STATUS
    OK: "bg-green-50 text-green-700 border-green-200",
    PROBLEM: "bg-red-50 text-red-700 border-red-200",
    NOT_AVAILABLE: "bg-slate-100 text-slate-600 border-slate-200",

    // BOOLEAN
    YES: "bg-green-50 text-green-700 border-green-200",
    NO: "bg-slate-100 text-slate-600 border-slate-200",
};

export const inspectionItemTypeBadgeConfig: Record<string, string> = {
    PHOTO: "bg-blue-50 text-blue-700 border-blue-200",
};