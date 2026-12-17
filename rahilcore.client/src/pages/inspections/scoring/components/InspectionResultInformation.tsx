import { useState } from "react";
import { Pencil } from "lucide-react";

import type { InspectionScoringResponse } from "../../../../types/inspection";
import { Button } from "../../../../components/ui/button";
import InspectionResultInformationDialog from "../dialogs/InspectionResultInformationDialog";

export interface InspectionResultInformationRequest {
    isOptimal: boolean;
    isTestDrive: boolean;
    isRepaint: boolean;
    inspectionNote: string | null;
}

interface InspectionResultInformationProps {
    scoring: InspectionScoringResponse;
    editable: boolean;
    onSave: (
        request: InspectionResultInformationRequest
    ) => Promise<void>;
}

export default function InspectionResultInformation({
    scoring,
    editable,
    onSave,
}: InspectionResultInformationProps) {
    const [open, setOpen] = useState(false);

    return (
        <>
            <section className="space-y-4 rounded-xl border bg-card p-5">
                <div className="flex items-center justify-between gap-3">
                    <div>
                        <h3 className="font-semibold">
                            Inspection Result Information
                        </h3>

                        <p className="mt-1 text-xs text-muted-foreground">
                            General information about the inspection result.
                        </p>
                    </div>

                    {editable && (
                        <Button
                            type="button"
                            variant="outline"
                            size="sm"
                            onClick={() => setOpen(true)}
                        >
                            <Pencil className="mr-2 h-3.5 w-3.5" />
                            Edit
                        </Button>
                    )}
                </div>

                <div className="grid gap-5 border-t pt-4 sm:grid-cols-2">
                    <InfoItem
                        label="Optimal Condition"
                        value={scoring.isOptimal}
                    />

                    <InfoItem
                        label="Test Drive"
                        value={scoring.isTestDrive}
                    />

                    <InfoItem
                        label="Repaint"
                        value={scoring.isRepaint}
                    />

                    <div className="space-y-1 sm:col-span-2">
                        <p className="text-xs text-muted-foreground">
                            Inspection Note
                        </p>

                        <p className="whitespace-pre-wrap break-words text-sm font-medium">
                            {scoring.inspectionNote || "—"}
                        </p>
                    </div>
                </div>
            </section>

            <InspectionResultInformationDialog
                key={open ? "open" : "closed"}
                open={open}
                onOpenChange={setOpen}
                scoring={scoring}
                onSubmit={onSave}
            />
        </>
    );
}

function InfoItem({
    label,
    value,
}: {
    label: string;
    value: boolean;
}) {
    return (
        <div className="space-y-1">
            <p className="text-xs text-muted-foreground">{label}</p>

            <p className="text-sm font-medium">
                {value ? "Yes" : "No"}
            </p>
        </div>
    );
}