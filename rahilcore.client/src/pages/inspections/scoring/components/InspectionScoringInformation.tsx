
import type { ReactNode } from "react";
import {
    CalendarDays,
    Clock3,
    UserRound,
    ClipboardCheck,
    Award,
} from "lucide-react";
import type { InspectionScoringResponse } from "../../../../types/inspection";
import { formatDateTime } from "../../../../utils/date-utils";

interface InspectionScoringInformationProps {
    scoring: InspectionScoringResponse;
}

export default function InspectionScoringInformation({
    scoring,
}: InspectionScoringInformationProps) {
    return (
        <div className="rounded-xl border bg-card p-4 space-y-4">
            <h3 className="text-sm font-semibold">Scoring Information</h3>

            {/* Inspection Submission */}
            <div className="grid gap-x-6 gap-y-3 sm:grid-cols-2">
                <InfoItem
                    icon={<Clock3 className="h-4 w-4" />}
                    label="Started At"
                    value={formatDateTime(scoring.startedAt)}
                />

                <InfoItem
                    icon={<CalendarDays className="h-4 w-4" />}
                    label="Submitted At"
                    value={formatDateTime(scoring.submittedAt)}
                />

                <InfoItem
                    icon={<Clock3 className="h-4 w-4" />}
                    label="Received At"
                    value={formatDateTime(scoring.receivedAt)}
                />

                <InfoItem
                    icon={<UserRound className="h-4 w-4" />}
                    label="Submitted By"
                    value={scoring.submittedBy || "—"}
                />
            </div>

            {/* Scoring Result */}
            <div className="border-t pt-4 space-y-3">
                {/* Score & Grade */}
                <div className="grid gap-3 sm:grid-cols-2">
                    <ScoreCard
                        icon={<ClipboardCheck className="h-4 w-4" />}
                        label="Score"
                        value={scoring.currentScore?.toString() ?? "—"}
                    />

                    <ScoreCard
                        icon={<Award className="h-4 w-4" />}
                        label="Grade"
                        value={scoring.currentGrade || "—"}
                    />
                </div>

                {/* Scoring Activity */}
                <div className="grid gap-x-6 gap-y-3 sm:grid-cols-2">
                    <InfoItem
                        icon={<CalendarDays className="h-4 w-4" />}
                        label="Scored At"
                        value={formatDateTime(scoring.scoredAt)}
                    />

                    <InfoItem
                        icon={<UserRound className="h-4 w-4" />}
                        label="Scored By"
                        value={scoring.scoredBy || "—"}
                    />
                </div>

                {scoring.scoredNote && (
                    <NoteItem
                        label="Scored Note"
                        value={scoring.scoredNote}
                    />
                )}
            </div>

            {/* Approval */}
            <div className="border-t pt-4 space-y-3">
                <h4 className="text-sm font-medium">Approval</h4>

                <div className="grid gap-x-6 gap-y-3 sm:grid-cols-2">
                    <InfoItem
                        icon={<CalendarDays className="h-4 w-4" />}
                        label="Approved At"
                        value={formatDateTime(scoring.approvedAt)}
                    />

                    <InfoItem
                        icon={<UserRound className="h-4 w-4" />}
                        label="Approved By"
                        value={scoring.approvedBy || "—"}
                    />
                </div>

                {scoring.approvedNote && (
                    <NoteItem
                        label="Approved Note"
                        value={scoring.approvedNote}
                    />
                )}
            </div>
        </div>
    );
}

interface InfoItemProps {
    icon: ReactNode;
    label: string;
    value: string;
}

function InfoItem({ icon, label, value }: InfoItemProps) {
    return (
        <div className="min-w-0 space-y-1">
            <div className="flex items-center gap-1.5 text-muted-foreground">
                {icon}
                <span className="text-xs">{label}</span>
            </div>

            <p className="break-words text-sm font-medium">{value}</p>
        </div>
    );
}

interface ScoreCardProps {
    icon: ReactNode;
    label: string;
    value: string;
}

function ScoreCard({ icon, label, value }: ScoreCardProps) {
    return (
        <div className="rounded-lg border bg-muted/30 px-3 py-2.5 space-y-1">
            <div className="flex items-center gap-1.5 text-muted-foreground">
                {icon}
                <span className="text-xs">{label}</span>
            </div>

            <p className="text-lg font-semibold">{value}</p>
        </div>
    );
}

interface NoteItemProps {
    label: string;
    value: string;
}

function NoteItem({ label, value }: NoteItemProps) {
    return (
        <div className="space-y-1 rounded-md bg-muted/30 px-3 py-2">
            <p className="text-xs text-muted-foreground">{label}</p>
            <p className="break-words text-sm">{value}</p>
        </div>
    );
}
