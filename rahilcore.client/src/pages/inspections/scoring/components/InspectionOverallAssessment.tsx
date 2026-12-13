
import { useState } from "react";
import { Button } from "../../../../components/ui/button";
import type { InspectionScoringResponse } from "../../../../types/inspection";

interface InspectionOverallAssessmentProps {
    scoring: InspectionScoringResponse;
    onSubmit: (request: OverallAssessmentRequest) => Promise<void>;
}

export interface OverallAssessmentRequest {
    grade: string;
    note: string | null;
}

const GRADE_OPTIONS = ["A", "B+", "B", "B-", "C"];

function isScoringReadOnly(statusName: string) {
    const status = statusName
        .replace(/[\s-]+/g, "_")
        .toUpperCase();

    return ["AWAITING_APPROVAL", "APPROVED"].includes(status);
}

export default function InspectionOverallAssessment({
    scoring,
    onSubmit,
}: InspectionOverallAssessmentProps) {
    const [grade, setGrade] = useState(scoring.currentGrade ?? "");
    const [note, setNote] = useState(scoring.scoredNote ?? "");
    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const isReadOnly = isScoringReadOnly(scoring.statusName);

    const handleSubmit = async () => {
        if (isReadOnly || submitting) return;

        if (!grade) {
            setError("Please select an overall grade.");
            return;
        }

        try {
            setSubmitting(true);
            setError(null);

            await onSubmit({
                grade,
                note: note.trim() || null,
            });
        } catch (err) {
            console.error("Failed to submit overall assessment:", err);

            setError(
                err instanceof Error
                    ? err.message
                    : "Failed to submit overall assessment."
            );
        } finally {
            setSubmitting(false);
        }
    };

    return (
        <section className="rounded-xl border bg-card p-4 space-y-4">
            {/* Header */}
            <div className="flex flex-wrap items-start justify-between gap-2">
                <div className="space-y-1">
                    <h3 className="font-semibold">
                        Overall Assessment
                    </h3>

                    <p className="text-xs text-muted-foreground">
                        Provide the final assessment for this vehicle.
                    </p>
                </div>

                {isReadOnly && (
                    <span className="rounded-full border bg-muted px-2.5 py-1 text-xs font-medium text-muted-foreground">
                        Read Only
                    </span>
                )}
            </div>

            <form onSubmit={handleSubmit} className="space-y-4">
                {/* Overall Grade */}
                <div className="space-y-2">
                    <label className="text-xs font-medium text-muted-foreground">
                        Overall Grade
                        <span className="ml-1 text-destructive">*</span>
                    </label>

                    <div className="grid grid-cols-5 gap-2">
                        {GRADE_OPTIONS.map((option) => {
                            const selected = grade === option;

                            return (
                                <button
                                    key={option}
                                    type="button"
                                    disabled={isReadOnly || submitting}
                                    onClick={() => {
                                        setGrade(option);
                                        setError(null);
                                    }}
                                    className={`
                                        flex h-12 items-center justify-center
                                        rounded-lg border text-base font-semibold
                                        transition-colors
                                        ${selected
                                            ? "border-primary bg-primary text-primary-foreground"
                                            : "border-input bg-background hover:bg-muted"
                                        }
                                        disabled:cursor-not-allowed
                                        disabled:opacity-60
                                    `}
                                >
                                    {option}
                                </button>
                            );
                        })}
                    </div>
                </div>

                {/* Scoring Note */}
                <div className="space-y-2">
                    <label
                        htmlFor="scoring-note"
                        className="text-xs font-medium text-muted-foreground"
                    >
                        Scoring Note
                    </label>

                    <textarea
                        id="scoring-note"
                        value={note}
                        onChange={(event) => setNote(event.target.value)}
                        disabled={isReadOnly || submitting}
                        placeholder="Enter overall assessment note..."
                        rows={3}
                        className="flex w-full rounded-md border border-input bg-background px-3 py-2 text-sm shadow-sm placeholder:text-muted-foreground focus-visible:outline-none focus-visible:ring-1 focus-visible:ring-ring disabled:cursor-not-allowed disabled:opacity-60"
                    />
                </div>

                {/* Validation Error */}
                {error && (
                    <p className="text-sm text-destructive">
                        {error}
                    </p>
                )}

                {/* Action */}
                {!isReadOnly && (
                    <div className="flex justify-end border-t pt-4">
                        <Button
                            type="submit"
                            disabled={submitting || !grade}
                        >
                            {submitting ? "Submitting..." : "Submit Score"}
                        </Button>
                    </div>
                )}
            </form>
        </section>
    );
}
