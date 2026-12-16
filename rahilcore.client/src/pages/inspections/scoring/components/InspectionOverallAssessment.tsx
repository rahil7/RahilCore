
import { useState } from "react";

import { Button } from "../../../../components/ui/button";
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "../../../../components/ui/dialog";
import { FormTextarea } from "../../../../components/common/FormTextarea";

import type { InspectionScoringResponse } from "../../../../types/inspection";

export type ScoringMode = "SCORING" | "APPROVAL" | "VIEW";

interface InspectionOverallAssessmentProps {
    scoring: InspectionScoringResponse;
    mode: ScoringMode;
    onSubmit: (request: OverallAssessmentRequest) => Promise<void>;
    onApprove?: (note: string) => Promise<void>;
    onReject?: (note: string) => Promise<void>;
}

export interface OverallAssessmentRequest {
    grade: string;
    note: string | null;
}

type ApprovalAction = "APPROVE" | "REJECT";

const GRADE_OPTIONS = ["A", "B+", "B", "B-", "C"];

export default function InspectionOverallAssessment({
    scoring,
    mode,
    onSubmit,
    onApprove,
    onReject,
}: InspectionOverallAssessmentProps) {
    const [grade, setGrade] = useState(scoring.currentGrade ?? "");
    const [note, setNote] = useState(scoring.scoredNote ?? "");

    const [submitting, setSubmitting] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const [approvalDialogOpen, setApprovalDialogOpen] = useState(false);
    const [approvalAction, setApprovalAction] =
        useState<ApprovalAction>("APPROVE");
    const [approvalNote, setApprovalNote] = useState("");

    const isReadOnly = mode !== "SCORING";

    const openApprovalDialog = (action: ApprovalAction) => {
        setApprovalAction(action);
        setApprovalNote("");
        setError(null);
        setApprovalDialogOpen(true);
    };

    const handleSubmit = async (
        event: Parameters<
            NonNullable<React.ComponentProps<"form">["onSubmit"]>
        >[0]
    ) => {
        event.preventDefault();

        if (mode !== "SCORING" || submitting) return;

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

    const handleApprovalAction = async () => {
        if (submitting) return;

        const trimmedNote = approvalNote.trim();

        if (!trimmedNote) {
            setError(
                approvalAction === "APPROVE"
                    ? "Approval note is required."
                    : "Reject note is required."
            );
            return;
        }

        const action =
            approvalAction === "APPROVE"
                ? onApprove
                : onReject;

        if (!action) return;

        try {
            setSubmitting(true);
            setError(null);

            await action(trimmedNote);

            setApprovalDialogOpen(false);
            setApprovalNote("");
        } catch (err) {
            console.error("Failed to process scoring approval:", err);

            setError(
                err instanceof Error
                    ? err.message
                    : "Failed to process scoring action."
            );
        } finally {
            setSubmitting(false);
        }
    };

    const isApprove = approvalAction === "APPROVE";

    return (
        <>
            <section className="space-y-4 rounded-xl border bg-card p-4">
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
                            {mode === "APPROVAL"
                                ? "Pending Approval"
                                : "Read Only"}
                        </span>
                    )}
                </div>

                <form onSubmit={handleSubmit} className="space-y-4">
                    {/* Overall Grade */}
                    <div className="space-y-2">
                        <label className="text-xs font-medium text-muted-foreground">
                            Overall Grade
                            {mode === "SCORING" && (
                                <span className="ml-1 text-destructive">
                                    *
                                </span>
                            )}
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
                    <FormTextarea
                        label="Scoring Note"
                        placeholder="Enter overall assessment note..."
                        value={note}
                        onChange={(e) => setNote(e.target.value)}
                        rows={3}
                        disabled={isReadOnly || submitting}
                    />

                    {/* Validation Error */}
                    {error && mode === "SCORING" && (
                        <p className="text-sm text-destructive">
                            {error}
                        </p>
                    )}

                    {/* Scoring Action */}
                    {mode === "SCORING" && (
                        <div className="flex justify-end border-t pt-4">
                            <Button
                                type="submit"
                                disabled={submitting || !grade}
                            >
                                {submitting ? "Submitting..." : "Submit Score"}
                            </Button>
                        </div>
                    )}

                    {/* Approval Action */}
                    {mode === "APPROVAL" && (
                        <div className="flex flex-wrap justify-end gap-2 border-t pt-4">
                            <Button
                                type="button"
                                variant="outline"
                                disabled={submitting}
                                onClick={() =>
                                    openApprovalDialog("REJECT")
                                }
                            >
                                Reject
                            </Button>

                            <Button
                                type="button"
                                disabled={submitting}
                                onClick={() =>
                                    openApprovalDialog("APPROVE")
                                }
                            >
                                Approve
                            </Button>
                        </div>
                    )}
                </form>
            </section>

            {/* Approval / Reject Dialog */}
            <Dialog
                open={approvalDialogOpen}
                onOpenChange={(open) => {
                    if (!submitting) {
                        setApprovalDialogOpen(open);
                        if (!open) setError(null);
                    }
                }}
            >
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>
                            {isApprove
                                ? "Approve Scoring"
                                : "Reject Scoring"}
                        </DialogTitle>

                        <DialogDescription>
                            {isApprove
                                ? "Confirm the scoring result and provide an approval note."
                                : "Provide a reason for requesting scoring rejection."}
                        </DialogDescription>
                    </DialogHeader>

                    <div className="space-y-2">
                        <FormTextarea
                            label={isApprove ? "Approval Note" : "Reject Note"}
                            placeholder={
                                isApprove
                                    ? "Enter approval note..."
                                    : "Enter reason for rejection..."
                            }
                            value={approvalNote}
                            onChange={(e) => {
                                setApprovalNote(e.target.value);
                                setError(null);
                            }}
                            rows={4}
                            disabled={submitting}
                        />

                        {error && mode === "APPROVAL" && (
                            <p className="text-sm text-destructive">
                                {error}
                            </p>
                        )}
                    </div>

                    <DialogFooter>
                        <Button
                            type="button"
                            variant="outline"
                            disabled={submitting}
                            onClick={() => setApprovalDialogOpen(false)}
                        >
                            Cancel
                        </Button>

                        <Button
                            type="button"
                            disabled={submitting || !approvalNote.trim()}
                            onClick={handleApprovalAction}
                            variant={isApprove ? "default" : "destructive"}
                        >
                            {submitting
                                ? "Processing..."
                                : isApprove
                                    ? "Confirm Approval"
                                    : "Confirm Rejected"}
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>
        </>
    );
}
