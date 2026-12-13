
import { useState } from "react";
import { Link } from "react-router-dom";
import { Maximize2, CarFront } from "lucide-react";

import type { InspectionScoringResponse } from "../../../../types/inspection";
import StatusBadge from "../../../../components/shared/StatusBadge";
import { inspectionStatusConfig } from "../../../../config/status-config";
import {
    Dialog,
    DialogContent,
    DialogTitle,
} from "../../../../components/ui/dialog";

interface InspectionScoringHeaderProps {
    scoring: InspectionScoringResponse;
    photoUrl?: string | null;
    photoLoading?: boolean;
}

export default function InspectionScoringHeader({
    scoring,
    photoUrl,
    photoLoading,
}: InspectionScoringHeaderProps) {
    const [previewOpen, setPreviewOpen] = useState(false);

    const vehicle = scoring.vehicle;

    const vehicleDescription = [
        vehicle?.brand,
        vehicle?.model,
        vehicle?.variant,
    ]
        .filter((part) => part != null && String(part).trim() !== "")
        .join(" · ");

    const vehicleDetails = [
        vehicle?.yearOfManufacture != null
            ? String(vehicle.yearOfManufacture)
            : null,
        vehicle?.exteriorColor,
    ]
        .filter(Boolean)
        .join(" · ");

    return (
        <>
            <section className="rounded-xl border bg-card p-5 space-y-4">
                {/* Inspection Identity */}
                <div className="flex flex-wrap items-start justify-between gap-3">
                    <div className="min-w-0 space-y-1">
                        <h2 className="text-lg font-semibold tracking-tight">
                            {scoring.inspectionNo}
                        </h2>

                        <div className="text-sm text-muted-foreground">
                            Order{" "}
                            <Link
                                to={`/orders/${scoring.orderId}`}
                                target="_blank"
                                className="font-medium text-primary hover:underline"
                            >
                                {scoring.orderNo}
                            </Link>
                        </div>
                    </div>

                    <StatusBadge
                        statusId={scoring.statusId}
                        label={scoring.statusName}
                        config={inspectionStatusConfig}
                    />
                </div>

                {/* Vehicle Identity */}
                <div className="flex items-center gap-3 border-t pt-4">
                    <div className="h-24 w-32 shrink-0 overflow-hidden rounded-lg border bg-muted">
                        {photoLoading ? (
                            <div className="h-full w-full animate-pulse bg-muted" />
                        ) : photoUrl ? (
                            <button
                                type="button"
                                onClick={() => setPreviewOpen(true)}
                                className="group relative block h-full w-full cursor-zoom-in"
                                aria-label="View vehicle photo"
                            >
                                <img
                                    src={photoUrl}
                                    alt="Vehicle"
                                    className="h-full w-full object-cover object-center transition-transform duration-200 group-hover:scale-105"
                                />

                                <div className="absolute inset-0 flex items-center justify-center bg-black/0 transition-colors duration-200 group-hover:bg-black/30">
                                    <Maximize2 className="h-5 w-5 text-white opacity-0 transition-opacity duration-200 group-hover:opacity-100" />
                                </div>
                            </button>
                        ) : (
                            <div className="flex h-full items-center justify-center">
                                <CarFront className="h-7 w-7 text-muted-foreground" />
                            </div>
                        )}
                    </div>

                    <div className="min-w-0 space-y-1">
                        <p className="text-base font-semibold">
                            {vehicle?.plateNo || "—"}
                        </p>

                        <p className="break-words text-sm text-muted-foreground">
                            {vehicleDescription || "—"}
                        </p>

                        {vehicleDetails && (
                            <p className="text-xs text-muted-foreground">
                                {vehicleDetails}
                            </p>
                        )}
                    </div>
                </div>
            </section>

            {/* Vehicle Photo Preview */}
            <Dialog
                open={previewOpen}
                onOpenChange={setPreviewOpen}
            >
                <DialogContent className="w-fit max-w-[95vw] border-none bg-black p-2 sm:max-w-[95vw]">
                    <DialogTitle className="sr-only">
                        Vehicle Photo Preview
                    </DialogTitle>

                    {photoUrl && (
                        <img
                            src={photoUrl}
                            alt="Vehicle Preview"
                            className="block max-h-[90vh] max-w-[90vw] h-auto w-auto rounded-md object-contain"
                        />
                    )}
                </DialogContent>
            </Dialog>
        </>
    );
}
