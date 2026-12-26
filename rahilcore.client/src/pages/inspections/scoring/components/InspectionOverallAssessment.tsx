import { toast } from "sonner";
import { useState } from "react";
import {
    ChartNoAxesColumnIncreasing,
    ClipboardCheck,
    FileSearch,
} from "lucide-react";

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
import { InspectionStatus } from "../../../../config/status-config";

export type ScoringMode = "SCORING" | "APPROVAL" | "VIEW";

interface InspectionOverallAssessmentProps {
    scoring: InspectionScoringResponse;
    mode: ScoringMode;
    onSubmit: (request: OverallAssessmentRequest) => Promise<void>;
    onApprove?: (note: string) => Promise<void>;
    onReject?: (note: string) => Promise<void>;
    onRevision?: (note: string) => Promise<void>;
    reportGenerated: boolean;
    previewLoading: boolean;
    onPreviewReport: () => Promise<void>;
}

export interface OverallAssessmentRequest {
    grade: string;
    interiorGrade: string;
    exteriorGrade: string;
    engineGrade: string;
    reportNote: string;
    isMajorAccidentFree: boolean;
    isFloodFree: boolean;
    note: string;
}

type ApprovalAction = "APPROVE" | "REJECT" | "REVISION";

const GRADE_OPTIONS = ["A", "B+", "B", "B-", "C"];

export default function InspectionOverallAssessment({
    scoring,
    mode,
    onSubmit,
    onApprove,
    onReject,
    onRevision,
    reportGenerated,
    previewLoading,
    onPreviewReport
}: InspectionOverallAssessmentProps) {
    // Vehicle Scoring
    const [grade, setGrade] = useState(scoring.currentGrade ?? "");
    const [interiorGrade, setInteriorGrade] = useState(
        scoring.interiorGrade ?? ""
    );
    const [exteriorGrade, setExteriorGrade] = useState(
        scoring.exteriorGrade ?? ""
    );
    const [engineGrade, setEngineGrade] = useState(
        scoring.engineGrade ?? ""
    );

    // Additional Assessment
    const [reportNote, setReportNote] = useState(
        scoring.reportNote ?? ""
    );
    const [isMajorAccidentFree, setIsMajorAccidentFree] = useState(
        scoring.isMajorAccidentFree ?? true
    );

    const [isFloodFree, setIsFloodFree] = useState(
        scoring.isFloodFree ?? true
    );
    const [note, setNote] = useState(scoring.scoredNote ?? "");

    const [submitting, setSubmitting] = useState(false);

    // Approval Dialog
    const [approvalDialogOpen, setApprovalDialogOpen] = useState(false);
    const [approvalAction, setApprovalAction] = useState<ApprovalAction>("APPROVE");
    const [approvalNote, setApprovalNote] = useState("");

    const isReadOnly = mode !== "SCORING";

    const openApprovalDialog = (action: ApprovalAction) => {
        setApprovalAction(action);
        setApprovalNote("");
        setApprovalDialogOpen(true);
    };

    // Submit Scoring
    const handleSubmit = async (
        event: Parameters<
            NonNullable<React.ComponentProps<"form">["onSubmit"]>
        >[0]
    ) => {
        event.preventDefault();

        if (mode !== "SCORING" || submitting) return;

        if (!grade) {
            toast.error("Please select an overall grade.");
            return;
        }

        if (!interiorGrade || !exteriorGrade || !engineGrade) {
            toast.error("Please complete all inspection grades.");
            return;
        }

        if (!reportNote.trim()) {
            toast.error("Catatan Inspector wajib diisi.");
            return;
        }

        if (!note.trim()) {
            toast.error("Scoring Note wajib diisi.");
            return;
        }

        try {
            setSubmitting(true);

            await onSubmit({
                grade,
                interiorGrade,
                exteriorGrade,
                engineGrade,
                reportNote: reportNote.trim(),
                isMajorAccidentFree,
                isFloodFree,
                note: note.trim(),
            });

            toast.success("Scoring submitted successfully.");
        } catch (err) {
            console.error("Failed to submit overall assessment:", err);

            toast.error(
                err instanceof Error
                    ? err.message
                    : "Failed to submit overall assessment."
            );
        } finally {
            setSubmitting(false);
        }
    };

    // Approval / Reject
    const handleApprovalAction = async () => {
        if (submitting) return;

        const trimmedNote = approvalNote.trim();

        if (!trimmedNote) {
            toast.error(
                approvalAction === "APPROVE"
                    ? "Approval note is required."
                    : approvalAction === "REJECT"
                        ? "Reject note is required."
                        : "Revision note is required."
            );
            return;
        }

        const action =
            approvalAction === "APPROVE"
                ? onApprove
                : approvalAction === "REJECT"
                    ? onReject
                    : onRevision;

        if (!action) return;

        try {
            setSubmitting(true);

            await action(trimmedNote);

            toast.success(
                approvalAction === "APPROVE"
                    ? "Scoring approved successfully."
                    : approvalAction === "REJECT"
                        ? "Scoring rejected successfully."
                        : "Scoring revision requested successfully."
            );

            setApprovalDialogOpen(false);
            setApprovalNote("");
        } catch (err) {
            console.error("Failed to process scoring approval:", err);

            toast.error(
                err instanceof Error
                    ? err.message
                    : "Failed to process scoring action."
            );
        } finally {
            setSubmitting(false);
        }
    };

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

                    {/* Vehicle Scoring */}
                    <div className="space-y-3 rounded-lg border p-3">
                        <div className="flex items-center gap-2">
                            <ChartNoAxesColumnIncreasing className="h-4 w-4 text-muted-foreground" />

                            <h4 className="text-sm font-semibold">
                                Vehicle Scoring
                            </h4>
                        </div>

                        {/* Overall Grade */}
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
                                        }}
                                        className={`
                                            flex h-10 items-center justify-center
                                            rounded-md border text-sm font-semibold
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

                        {/* Component Grades */}
                        <div className="grid gap-3 sm:grid-cols-3">
                            <GradeField
                                label="Interior"
                                value={interiorGrade}
                                onChange={(value) => {
                                    setInteriorGrade(value);
                                }}
                                disabled={isReadOnly || submitting}
                            />

                            <GradeField
                                label="Eksterior"
                                value={exteriorGrade}
                                onChange={(value) => {
                                    setExteriorGrade(value);
                                }}
                                disabled={isReadOnly || submitting}
                            />

                            <GradeField
                                label="Mesin & Transmisi"
                                value={engineGrade}
                                onChange={(value) => {
                                    setEngineGrade(value);
                                }}
                                disabled={isReadOnly || submitting}
                            />
                        </div>
                    </div>

                    {/* Additional Assessment */}
                    <div className="space-y-4 rounded-lg border p-3">
                        <div className="flex items-center gap-2">
                            <ClipboardCheck className="h-4 w-4 text-muted-foreground" />

                            <h4 className="text-sm font-semibold">
                                Additional Assessment
                            </h4>
                        </div>

                        {/* Accident & Flood Assessment */}
                        <div className="grid gap-4 sm:grid-cols-2">
                            <BooleanField
                                label="Bebas Tabrakan Besar"
                                value={isMajorAccidentFree}
                                onChange={setIsMajorAccidentFree}
                                disabled={isReadOnly || submitting}
                            />

                            <BooleanField
                                label="Bebas Terendam Banjir"
                                value={isFloodFree}
                                onChange={setIsFloodFree}
                                disabled={isReadOnly || submitting}
                            />
                        </div>

                        {/* Inspector Note */}
                        <FormTextarea
                            label="Catatan Inspector"
                            placeholder="Enter report note..."
                            value={reportNote}
                            onChange={(e) => setReportNote(e.target.value)}
                            rows={3}
                            disabled={isReadOnly || submitting}
                        />
                    </div>

                    {/* Scoring Note */}
                    <FormTextarea
                        label="Scoring Note"
                        placeholder="Enter scoring note..."
                        value={note}
                        onChange={(e) => setNote(e.target.value)}
                        rows={3}
                        disabled={isReadOnly || submitting}
                    />


                    {/* Scoring Action */}
                    {mode === "SCORING" && (
                        <div className="flex justify-end border-t pt-4">
                            <Button
                                type="submit"
                                disabled={
                                    submitting ||
                                    !grade ||
                                    !interiorGrade ||
                                    !exteriorGrade ||
                                    !engineGrade
                                }
                            >
                                {submitting ? "Submitting..." : "Submit Score"}
                            </Button>
                        </div>
                    )}

                    {/* Revision Action */}
                    {scoring.statusId === InspectionStatus.APPROVED &&
                        scoring.canRevision && (
                            <div className="flex justify-end border-t pt-4">
                                <Button
                                    type="button"
                                    variant="outline"
                                    disabled={submitting}
                                    onClick={() => openApprovalDialog("REVISION")}
                                >
                                    Revision
                                </Button>
                            </div>
                        )}

                    {/* Approval Action */}
                    {mode === "APPROVAL" && (
                        <div className="flex flex-wrap justify-end gap-2 border-t pt-4">
                            <Button
                                type="button"
                                variant="outline"
                                disabled={submitting || previewLoading}
                                onClick={() => void onPreviewReport()}
                            >
                                <FileSearch className="mr-2 h-4 w-4" />
                                {reportGenerated ? "Preview Documents" : "Preview Report"}
                            </Button>

                            <Button
                                type="button"
                                variant="outline"
                                disabled={submitting}
                                onClick={() => openApprovalDialog("REJECT")}
                            >
                                Reject
                            </Button>

                            <Button
                                type="button"
                                disabled={submitting || !reportGenerated || previewLoading}
                                onClick={() => openApprovalDialog("APPROVE")}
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
                    }
                }}
            >
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>
                            {approvalAction === "APPROVE"
                                ? "Approve Scoring"
                                : approvalAction === "REJECT"
                                    ? "Reject Scoring"
                                    : "Request Scoring Revision"}
                        </DialogTitle>

                        <DialogDescription>
                            {approvalAction === "APPROVE"
                                ? "Confirm the scoring result and provide an approval note."
                                : approvalAction === "REJECT"
                                    ? "Provide a reason for rejecting this scoring."
                                    : "Provide details of the changes required for the inspector."}
                        </DialogDescription>
                    </DialogHeader>

                    <div className="space-y-2">
                        <FormTextarea
                            label={
                                approvalAction === "APPROVE"
                                    ? "Approval Note"
                                    : approvalAction === "REJECT"
                                        ? "Reject Note"
                                        : "Revision Note"
                            }
                            placeholder={
                                approvalAction === "APPROVE"
                                    ? "Enter approval note..."
                                    : approvalAction === "REJECT"
                                        ? "Enter reason for rejection..."
                                        : "Enter revision instructions..."
                            }
                            value={approvalNote}
                            onChange={(e) => {
                                setApprovalNote(e.target.value);
                            }}
                            rows={4}
                            disabled={submitting}
                        />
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
                            variant={approvalAction === "REJECT" ? "destructive" : "default"}
                        >
                            {submitting
                                ? "Processing..."
                                : approvalAction === "APPROVE"
                                    ? "Confirm Approval"
                                    : approvalAction === "REJECT"
                                        ? "Confirm Rejection"
                                        : "Request Revision"}
                        </Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>
        </>
    );
}

// Boolean Field
function BooleanField({
    label,
    value,
    onChange,
    disabled,
}: {
    label: string;
    value: boolean;
    onChange: (value: boolean) => void;
    disabled: boolean;
}) {
    return (
        <div className="flex flex-col gap-2">
            <label className="block text-sm font-medium">
                {label}
            </label>

            <div className="grid grid-cols-2 gap-2">
                {[true, false].map((option) => (
                    <button
                        key={String(option)}
                        type="button"
                        disabled={disabled}
                        onClick={() => onChange(option)}
                        className={`
                            h-10 rounded-md border text-sm font-medium
                            transition-colors
                            ${value === option
                                ? "border-primary bg-primary text-primary-foreground"
                                : "border-input bg-background hover:bg-muted"
                            }
                            disabled:cursor-not-allowed
                            disabled:opacity-60
                        `}
                    >
                        {option ? "Yes" : "No"}
                    </button>
                ))}
            </div>
        </div>
    );
}

// Grade Field
function GradeField({
    label,
    value,
    onChange,
    disabled,
}: {
    label: string;
    value: string;
    onChange: (value: string) => void;
    disabled: boolean;
}) {
    return (
        <div className="flex flex-col gap-2">
            <label className="block text-sm font-medium">
                {label}
                <span className="ml-1 text-destructive">*</span>
            </label>

            <div className="grid grid-cols-5 gap-1.5">
                {GRADE_OPTIONS.map((option) => {
                    const selected = value === option;

                    return (
                        <button
                            key={option}
                            type="button"
                            disabled={disabled}
                            onClick={() => onChange(option)}
                            className={`
                                flex h-8 items-center justify-center
                                rounded-md border text-xs font-medium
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
    );
}
