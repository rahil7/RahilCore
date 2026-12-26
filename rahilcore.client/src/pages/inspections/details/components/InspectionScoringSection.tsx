
import {
    Lock,
    Play,
    Eye,
    ClipboardCheck,
    UserRound,
    CalendarClock,
} from "lucide-react";

import { Button } from "../../../../components/ui/button";
import {
    isInspectorScorer,
    canApproveScoring,
} from "../../../../contexts/auth-permissions";

import {
    InspectionStatus,
    inspectionStatusConfig,
    inspectionStatusLabel,
} from "../../../../config/status-config";

import type { InspectionScore } from "../../../../types/inspection";

interface InspectionScoringSectionProps {
    statusId: number;
    userLevel: string | undefined;
    score: InspectionScore | null;
    isLoading?: boolean;
    onScoringClick?: () => void;
}

function formatDateTime(value: string | null | undefined) {
    if (!value) return "—";

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) return "—";

    return new Intl.DateTimeFormat("id-ID", {
        day: "2-digit",
        month: "short",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit",
    }).format(date);
}

export default function InspectionScoringSection({
    statusId,
    userLevel,
    score,
    isLoading = false,
    onScoringClick,
}: InspectionScoringSectionProps) {
    const canScore = isInspectorScorer(userLevel);
    const canApprove = canApproveScoring(userLevel);

    let actionLabel: string | null = null;
    let actionType: "SCORING" | "APPROVAL" | "VIEW" | null = null;

    if (canScore) {
        switch (statusId) {
            case InspectionStatus.SUBMITTED:
            case InspectionStatus.REJECTED:
            case InspectionStatus.REVISION:
                actionLabel = "Start Scoring";
                actionType = "SCORING";
                break;

            case InspectionStatus.UNDER_SCORING:
                actionLabel = "Continue Scoring";
                actionType = "SCORING";
                break;

            case InspectionStatus.AWAITING_APPROVAL:
                if (canApprove) {
                    actionLabel = "Approval Scoring";
                    actionType = "APPROVAL";
                } else if (userLevel === "SA") {
                    actionLabel = "View Scoring";
                    actionType = "VIEW";
                }
                break;

            case InspectionStatus.APPROVED:
                actionLabel = "View Scoring";
                actionType = "VIEW";
                break;
        }
    }

    const statusLabel =
        inspectionStatusLabel[statusId] ?? "Unknown Status";

    const hideLockedMessage =
        statusId === InspectionStatus.AWAITING_APPROVAL &&
        userLevel === "LEADER_INSPECTOR";

    return (
        <section className="rounded-xl border bg-card p-5 space-y-4">
            {/* Header */}
            <div className="flex items-center justify-between gap-3">
                <div>
                    <h3 className="font-semibold">Scoring Summary</h3>
                    <p className="mt-1 text-xs text-muted-foreground">
                        Inspection evaluation overview
                    </p>
                </div>

                <span
                    className={`rounded-full border px-2.5 py-1 text-xs font-medium ${inspectionStatusConfig[statusId] ?? ""
                        }`}
                >
                    {statusLabel}
                </span>
            </div>

            <div className="border-t" />

            {/* Summary */}
            <div className="flex items-center gap-5">
                {/* Grade */}
                <div className="flex h-[76px] w-[76px] shrink-0 flex-col items-center justify-center rounded-lg bg-muted/60">
                    <span className="text-[10px] font-semibold tracking-wider text-muted-foreground">
                        GRADE
                    </span>
                    <span className="text-2xl font-bold">
                        {score?.currentGrade ?? "—"}
                    </span>
                </div>

                {/* Scoring Information */}
                <div className="grid flex-1 grid-cols-2 gap-4">
                    <div className="min-w-0 space-y-1.5">
                        <div className="flex items-center gap-1.5 text-muted-foreground">
                            <UserRound className="h-3.5 w-3.5 shrink-0" />
                            <span className="text-xs">Scored By</span>
                        </div>

                        <p className="text-sm font-medium break-words">
                            {score?.scoredBy ?? "—"}
                        </p>
                    </div>

                    <div className="min-w-0 space-y-1.5">
                        <div className="flex items-center gap-1.5 text-muted-foreground">
                            <CalendarClock className="h-3.5 w-3.5 shrink-0" />
                            <span className="text-xs">Scored At</span>
                        </div>

                        <p className="text-sm font-medium">
                            {formatDateTime(score?.scoredAt)}
                        </p>
                    </div>
                </div>
            </div>

            {/* Action */}
            {actionLabel && actionType ? (
                <div className="flex justify-end border-t pt-3">
                    <Button
                        size="sm"
                        onClick={onScoringClick}
                        disabled={isLoading}
                    >
                        {actionType === "VIEW" ? (
                            <Eye className="h-4 w-4" />
                        ) : actionType === "APPROVAL" ? (
                            <ClipboardCheck className="h-4 w-4" />
                        ) : (
                            <Play className="h-4 w-4" />
                        )}

                        {isLoading ? "Please wait..." : actionLabel}
                    </Button>
                </div>
            ) : !hideLockedMessage ? (
                <div className="rounded-lg bg-muted/50 p-3">
                    <div className="flex items-start gap-2">
                        <Lock className="mt-0.5 h-4 w-4 shrink-0 text-muted-foreground" />

                        <div className="space-y-1">
                            <p className="text-sm font-medium">
                                Scoring is locked
                            </p>
                            <p className="text-xs text-muted-foreground">
                                Scoring is not available for your role or
                                the current inspection status.
                            </p>
                        </div>
                    </div>
                </div>
            ) : null}
        </section>
    );

}
