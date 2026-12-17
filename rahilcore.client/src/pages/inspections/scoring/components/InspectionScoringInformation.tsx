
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
        !!scoring.approvalNote;

    return (
        <section className="rounded-xl border bg-card p-5 space-y-4">
            <h3 className="font-semibold">
                Scoring Information
            </h3>

            <div className="grid grid-cols-1 gap-5 md:grid-cols-2">

                {/* Overall Grade */}
                <div className="flex min-h-44 flex-col items-center justify-center rounded-lg border bg-muted/20 p-5 text-center">
                    <p className="text-sm text-muted-foreground">
                        Overall Grade
                    </p>

                    <p className="mt-2 text-5xl font-bold tracking-tight">
                        {scoring.currentGrade || "—"}
                    </p>
                </div>

                <div className="grid grid-cols-3 gap-4">
                    <InfoItem
                        label="Interior Grade"
                        value={scoring.interiorGrade || "—"}
                    />

                    <InfoItem
                        label="Exterior Grade"
                        value={scoring.exteriorGrade || "—"}
                    />

                    <InfoItem
                        label="Engine Grade"
                        value={scoring.engineGrade || "—"}
                    />
                </div>

                {/* Inspection Assessment */}
                <div className="border-t pt-4 space-y-4">
                    <h4 className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                        Inspection Assessment
                    </h4>

                    <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                        <InfoItem
                            label="Bebas Tabrakan Besar"
                            value={scoring.isMajorAccidentFree ? "Yes" : "No"}
                        />

                        <InfoItem
                            label="Bebas Terendam Banjir"
                            value={scoring.isFloodFree ? "Yes" : "No"}
                        />
                    </div>

                    <div className="space-y-1">
                        <p className="text-xs text-muted-foreground">
                            Catatan Inspector
                        </p>

                        <p className="break-words whitespace-pre-wrap text-sm leading-relaxed">
                            {scoring.reportNote || "—"}
                        </p>
                    </div>
                </div>

                {/* Scoring Activity */}
                <div className="min-w-0 space-y-4">
                    <h4 className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                        Scoring Activity
                    </h4>

                    {hasScoringActivity ? (
                        <>
                            <div className="grid grid-cols-2 gap-4">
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
                                <div className="space-y-1">
                                    <p className="text-xs text-muted-foreground">
                                        Scoring Note
                                    </p>

                                    <p className="break-words whitespace-pre-wrap text-sm leading-relaxed">
                                        {scoring.scoredNote}
                                    </p>
                                </div>
                            )}
                        </>
                    ) : (
                        <p className="text-sm text-muted-foreground">
                            Scoring has not been completed yet.
                        </p>
                    )}
                </div>
            </div>

            {/* Approval Activity */}
            {hasApproval && (
                <div className="border-t pt-4 space-y-4">
                    <h4 className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                        Approval Activity
                    </h4>

                    <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
                        <InfoItem
                            label="Approved At"
                            value={formatDateTime(scoring.approvedAt)}
                        />

                        <InfoItem
                            label="Approved By"
                            value={scoring.approvedBy || "—"}
                        />
                    </div>

                    {scoring.approvalNote && (
                        <div className="space-y-1">
                            <p className="text-xs text-muted-foreground">
                                Approval Note
                            </p>

                            <p className="break-words whitespace-pre-wrap text-sm leading-relaxed">
                                {scoring.approvalNote}
                            </p>
                        </div>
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
        <div className="min-w-0 space-y-1">
            <p className="text-xs text-muted-foreground">
                {label}
            </p>

            <p className="break-words text-sm font-medium">
                {value || "—"}
            </p>
        </div>
    );
}
