import { useState } from "react";

import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "../../../../components/ui/dialog";

import { Button } from "../../../../components/ui/button";
import { FormTextarea } from "../../../../components/common/FormTextarea";

import type { InspectionResultInformationRequest, InspectionScoringResponse } from "../../../../types/inspection";

interface InspectionResultInformationDialogProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    scoring: InspectionScoringResponse;
    onSubmit: (
        request: InspectionResultInformationRequest
    ) => Promise<void>;
}

export default function InspectionResultInformationDialog({
    open,
    onOpenChange,
    scoring,
    onSubmit,
}: InspectionResultInformationDialogProps) {
    const [isOptimal, setIsOptimal] = useState(scoring.isOptimal);
    const [isTestDrive, setIsTestDrive] = useState(scoring.isTestDrive);
    const [isRepaint, setIsRepaint] = useState(scoring.isRepaint);
    const [inspectionNote, setInspectionNote] = useState(
        scoring.inspectionNote ?? ""
    );

    const [submitting, setSubmitting] = useState(false);

    const handleSubmit = async (
        event: Parameters<
            NonNullable<React.ComponentProps<"form">["onSubmit"]>
        >[0]
    ) => {
        event.preventDefault();

        if (submitting) return;

        try {
            setSubmitting(true);

            await onSubmit({
                isOptimal,
                isTestDrive,
                isRepaint,
                inspectionNote: inspectionNote.trim(),
            });

            onOpenChange(false);
        } finally {
            setSubmitting(false);
        }
    };

    return (
        <Dialog open={open} onOpenChange={onOpenChange}>
            <DialogContent className="sm:max-w-xl">
                <DialogHeader>
                    <DialogTitle>
                        Edit Inspection Result Information
                    </DialogTitle>

                    <DialogDescription>
                        Update the general inspection result information.
                    </DialogDescription>
                </DialogHeader>

                <form onSubmit={handleSubmit} className="space-y-5">
                    <BooleanField
                        label="Optimal Condition"
                        value={isOptimal}
                        onChange={setIsOptimal}
                        disabled={submitting}
                    />

                    <BooleanField
                        label="Test Drive"
                        value={isTestDrive}
                        onChange={setIsTestDrive}
                        disabled={submitting}
                    />

                    <BooleanField
                        label="Repaint"
                        value={isRepaint}
                        onChange={setIsRepaint}
                        disabled={submitting}
                    />

                    <FormTextarea
                        label="Inspection Note"
                        placeholder="Enter inspection note..."
                        value={inspectionNote}
                        onChange={(event) =>
                            setInspectionNote(event.target.value)
                        }
                        rows={4}
                        disabled={submitting}
                    />

                    <DialogFooter>
                        <Button
                            type="button"
                            variant="outline"
                            onClick={() => onOpenChange(false)}
                            disabled={submitting}
                        >
                            Cancel
                        </Button>

                        <Button type="submit" disabled={submitting}>
                            {submitting ? "Saving..." : "Save Changes"}
                        </Button>
                    </DialogFooter>
                </form>
            </DialogContent>
        </Dialog>
    );
}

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
        <div className="space-y-2">
            <label className="text-sm font-medium">{label}</label>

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
                            disabled:cursor-not-allowed disabled:opacity-60
                        `}
                    >
                        {option ? "Yes" : "No"}
                    </button>
                ))}
            </div>
        </div>
    );
}