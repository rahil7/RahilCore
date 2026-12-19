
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
        <section className="space-y-5 rounded-xl border bg-card p-5">
            <h3 className="font-semibold">
                Scoring Information
            </h3>

            {/* Scoring Grades */}
            <div className="grid grid-cols-1 gap-3 md:grid-cols-2">
                <div className="flex min-h-36 flex-col items-center justify-center rounded-lg border bg-muted/20 p-4 text-center">
                    <p className="text-xs font-medium text-muted-foreground">
                        Overall Grade
                    </p>

                    <p className="mt-2 text-5xl font-bold tracking-tight text-primary">
                        {scoring.currentGrade || "—"}
                    </p>
                </div>

                <div className="grid grid-cols-3 gap-3">
                    <GradeCard
                        label="Interior"
                        value={scoring.interiorGrade}
                    />

                    <GradeCard
                        label="Exterior"
                        value={scoring.exteriorGrade}
                    />

                    <GradeCard
                        label="Engine"
                        value={scoring.engineGrade}
                    />
                </div>
            </div>

            {/* Assessment & Scoring Activity */}
            <div className="grid grid-cols-1 gap-5 border-t pt-5 md:grid-cols-2">
                {/* Inspection Assessment */}
                <div className="min-w-0 space-y-4">
                    <SectionTitle>
                        Inspection Assessment
                    </SectionTitle>

                    <div className="grid grid-cols-2 gap-4">
                        <InfoItem
                            label="Bebas Tabrakan Besar"
                            value={scoring.isMajorAccidentFree ? "Yes" : "No"}
                        />

                        <InfoItem
                            label="Bebas Terendam Banjir"
                            value={scoring.isFloodFree ? "Yes" : "No"}
                        />
                    </div>

                    <InfoItem
                        label="Catatan Inspector"
                        value={scoring.reportNote || "—"}
                        multiline
                    />
                </div>

                {/* Scoring Activity */}
                <div className="min-w-0 space-y-4">
                    <SectionTitle>
                        Scoring Activity
                    </SectionTitle>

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
                                <InfoItem
                                    label="Scoring Note"
                                    value={scoring.scoredNote}
                                    multiline
                                />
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
                <div className="space-y-4 border-t pt-5">
                    <SectionTitle>
                        Approval Activity
                    </SectionTitle>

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
                        <InfoItem
                            label="Approval Note"
                            value={scoring.approvalNote}
                            multiline
                        />
                    )}
                </div>
            )}
        </section>
    );
}

function GradeCard({
    label,
    value,
}: {
    label: string;
    value: string | null;
}) {
    return (
        <div className="flex min-h-36 min-w-0 flex-col items-center justify-center gap-2 rounded-lg border bg-muted/20 p-3 text-center">
            <p className="text-xs font-medium text-muted-foreground">
                {label}
            </p>

            <p className="text-3xl font-bold tracking-tight">
                {value || "—"}
            </p>
        </div>
    );
}

function SectionTitle({
    children,
}: {
    children: React.ReactNode;
}) {
    return (
        <h4 className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
            {children}
        </h4>
    );
}

function InfoItem({
    label,
    value,
    multiline = false,
}: {
    label: string;
    value: string;
    multiline?: boolean;
}) {
    return (
        <div className="min-w-0 space-y-1">
            <p className="text-xs text-muted-foreground">
                {label}
            </p>

            <p
                className={`break-words text-sm font-medium ${multiline ? "whitespace-pre-wrap leading-relaxed" : ""
                    }`}
            >
                {value || "—"}
            </p>
        </div>
    );
}
