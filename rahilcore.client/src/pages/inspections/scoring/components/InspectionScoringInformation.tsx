
import type { InspectionScoringResponse } from "../../../../types/inspection";
import { formatDateTime } from "../../../../utils/date-utils";

interface InspectionScoringInformationProps {
    scoring: InspectionScoringResponse;
}

export default function InspectionScoringInformation({
    scoring,
}: InspectionScoringInformationProps) {
    const hasScoringActivity =
        scoring.scoredAt != null ||
        !!scoring.scoredBy ||
        !!scoring.scoredNote;

    const hasApproval =
        scoring.approvedAt != null ||
        !!scoring.approvedBy ||
        !!scoring.approvedNote;

    return (
        <section className="rounded-xl border bg-card p-4 space-y-4">
            <h3 className="font-semibold">
                Scoring Information
            </h3>

            {/* Scoring Result */}
            <div className="grid grid-cols-2 gap-3">
                <ScoreCard
                    label="Score"
                    value={scoring.currentScore?.toString() ?? "—"}
                />

                <ScoreCard
                    label="Grade"
                    value={scoring.currentGrade || "—"}
                />
            </div>

            {/* Scoring Activity */}
            <div className="border-t pt-4 space-y-3">
                <h4 className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                    Scoring Activity
                </h4>

                <div className="grid grid-cols-1 gap-x-6 gap-y-3 sm:grid-cols-2 xl:grid-cols-3">
                    <InfoItem
                        label="Scored At"
                        value={formatDateTime(scoring.scoredAt)}
                    />

                    <InfoItem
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

                {!hasScoringActivity && (
                    <p className="text-xs text-muted-foreground">
                        Scoring has not been completed yet.
                    </p>
                )}
            </div>

            {/* Approval */}
            {hasApproval && (
                <div className="border-t pt-4 space-y-3">
                    <h4 className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                        Approval
                    </h4>

                    <div className="grid grid-cols-1 gap-x-6 gap-y-3 sm:grid-cols-2 xl:grid-cols-3">
                        <InfoItem
                            label="Approved At"
                            value={formatDateTime(scoring.approvedAt)}
                        />

                        <InfoItem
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
            )}
        </section>
    );
}

function InfoItem({
    label,
    value,
}: {
    label: string;
    value: string;
}) {
    return (
        <div className="min-w-0 space-y-0.5">
            <p className="text-xs text-muted-foreground">
                {label}
            </p>

            <p className="break-words text-sm font-medium">
                {value || "—"}
            </p>
        </div>
    );
}

function ScoreCard({
    label,
    value,
}: {
    label: string;
    value: string;
}) {
    return (
        <div className="rounded-lg border bg-muted/30 px-3 py-3 space-y-1">
            <p className="text-xs text-muted-foreground">
                {label}
            </p>

            <p className="text-xl font-semibold">
                {value}
            </p>
        </div>
    );
}

function NoteItem({
    label,
    value,
}: {
    label: string;
    value: string;
}) {
    return (
        <div className="space-y-1 rounded-md bg-muted/30 px-3 py-2">
            <p className="text-xs text-muted-foreground">
                {label}
            </p>

            <p className="break-words text-sm">
                {value}
            </p>
        </div>
    );
}
