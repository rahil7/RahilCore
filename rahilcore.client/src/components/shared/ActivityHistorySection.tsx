
import { ClipboardCheck, CircleDot } from "lucide-react";
import type { LucideIcon } from "lucide-react";
import { formatDateTime } from "../../utils/date-utils";

export interface InspectionHistory {
    id: number;
    fromStatus: string | null;
    toStatus: string | null;
    actionBy: string | null;
    actionAt: string | null;
    actionNote: string | null;
}

interface ActivityHistorySectionProps {
    activities?: InspectionHistory[];
}

const statusIcons: Record<string, LucideIcon> = {
    APPROVED: ClipboardCheck,
    REJECTED: ClipboardCheck,
    UNDER_SCORING: ClipboardCheck,
    AWAITING_APPROVAL: ClipboardCheck,
};

export default function ActivityHistorySection({
    activities = [],
}: ActivityHistorySectionProps) {
    return (
        <section className="rounded-xl border bg-card p-5">
            {/* Header */}
            <div className="mb-5 flex items-center justify-between">
                <h3 className="font-semibold">Activity History</h3>

                <span className="text-sm text-muted-foreground">
                    {activities.length} Activities
                </span>
            </div>

            {/* Activity List */}
            <div className="max-h-[300px] overflow-y-auto pr-2">
                {activities.length > 0 ? (
                    <div>

                        {activities.map((activity, index) => {
                            const Icon =
                                statusIcons[activity.toStatus ?? ""] ?? CircleDot;

                            const isLast = index === activities.length - 1;
                            const isInitialActivity = !activity.fromStatus;

                            return (
                                <div
                                    key={activity.id}
                                    className="relative flex gap-3"
                                >
                                    {/* Timeline */}
                                    <div className="relative flex shrink-0 flex-col items-center">
                                        <div className="z-10 flex h-9 w-9 items-center justify-center rounded-full border bg-muted">
                                            <Icon className="h-4 w-4 text-muted-foreground" />
                                        </div>

                                        {!isLast && (
                                            <div className="absolute top-9 bottom-0 w-px bg-border" />
                                        )}
                                    </div>

                                    {/* Activity Details */}
                                    <div
                                        className={`min-w-0 flex-1 ${!isLast ? "pb-6" : ""
                                            }`}
                                    >
                                        <p className="text-sm font-medium">
                                            {isInitialActivity
                                                ? activity.toStatus ?? "—"
                                                : `${activity.fromStatus} → ${activity.toStatus ?? "—"}`}
                                        </p>

                                        {activity.actionNote && (
                                            <p className="mt-1 text-sm text-muted-foreground">
                                                {activity.actionNote}
                                            </p>
                                        )}

                                        <p className="mt-2 text-xs text-muted-foreground">
                                            {activity.actionAt
                                                ? formatDateTime(activity.actionAt)
                                                : "—"}
                                            {" · "}
                                            {activity.actionBy ?? "Unknown"}
                                        </p>
                                    </div>
                                </div>
                            );
                        })}
                    </div>
                ) : (
                    <div className="flex flex-col items-center justify-center gap-2 rounded-lg border border-dashed py-8">
                        <CircleDot className="h-8 w-8 text-muted-foreground" />

                        <p className="text-sm text-muted-foreground">
                            No activity history available.
                        </p>
                    </div>
                )}
            </div>
        </section>
    );
}
