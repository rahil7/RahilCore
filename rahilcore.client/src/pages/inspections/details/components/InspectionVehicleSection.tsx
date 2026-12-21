
import { useState } from "react";
import { format, parseISO } from "date-fns";
import { Maximize2, Pencil } from "lucide-react";
import type { InspectionVehicle } from "../../../../types/inspection";
import { Button } from "../../../../components/ui/button";
import {
    Dialog,
    DialogContent,
    DialogTitle,
} from "../../../../components/ui/dialog";

interface InspectionVehicleSectionProps {
    vehicle: InspectionVehicle;
    photoUrl?: string | null;
    photoLoading?: boolean;
    canEdit?: boolean;
    onEdit?: () => void;
}

function formatDate(value: string | null) {
    if (!value) return "—";

    return format(parseISO(value), "dd MMM yyyy");
}

function formatNumber(value: number | null) {
    if (value == null) return "—";

    return new Intl.NumberFormat("id-ID").format(value);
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
                {value}
            </p>
        </div>
    );
}

export default function InspectionVehicleSection({
    vehicle,
    photoUrl,
    photoLoading,
    canEdit = false,
    onEdit,
}: InspectionVehicleSectionProps) {
    const [previewOpen, setPreviewOpen] = useState(false);

    const vehicleName = [vehicle.brand, vehicle.model]
        .filter(Boolean)
        .join(" ");

    const vehicleDescription = [vehicleName, vehicle.variant]
        .filter(Boolean)
        .join(" · ");

    const specifications = [
        {
            label: "Year of Manufacture",
            value: vehicle.yearOfManufacture?.toString() ?? "—",
        },
        {
            label: "Exterior Color",
            value: vehicle.exteriorColor || "—",
        },
        {
            label: "Body Type",
            value: vehicle.bodyType || "—",
        },
        {
            label: "Interior Color",
            value: vehicle.interiorColor || "—",
        },
        {
            label: "Interior Material",
            value: vehicle.interiorMaterial || "—",
        },
        {
            label: "Fuel Type",
            value: vehicle.fuelType || "—",
        },
        {
            label: "Transmission",
            value: vehicle.transmission || "—",
        },
        {
            label: "Engine Capacity",
            value:
                vehicle.engineCapacity != null
                    ? `${formatNumber(vehicle.engineCapacity)} cc`
                    : "—",
        },
        {
            label: "Odometer",
            value:
                vehicle.odometer != null
                    ? `${formatNumber(vehicle.odometer)} km`
                    : "—",
        },
    ];

    const identification = [
        {
            label: "VIN",
            value: vehicle.vin || "—",
        },
        {
            label: "Engine No.",
            value: vehicle.engineNo || "—",
        },
        {
            label: "Tax Expiry Date",
            value: formatDate(vehicle.taxExpiryDate),
        },
    ];

    const ownership = [
        {
            label: "Ownership Type",
            value: vehicle.ownershipType || "—",
        },
        {
            label: "First Ownership",
            value:
                vehicle.firstOwnership == null
                    ? "—"
                    : vehicle.firstOwnership
                        ? "Yes"
                        : "No",
        },
    ];

    return (
        <>
            <section className="rounded-xl border bg-card p-4 space-y-4">
                {/* Header */}
                <div className="flex items-center justify-between gap-3">
                    <h3 className="font-semibold">
                        Vehicle Information
                    </h3>

                    {canEdit && (
                        <Button
                            type="button"
                            variant="outline"
                            size="sm"
                            onClick={onEdit}
                        >
                            <Pencil className="h-3.5 w-3.5" />
                            Edit
                        </Button>
                    )}
                </div>

                {/* Vehicle Identity */}
                <div className="flex items-center gap-4">
                    {/* Vehicle Photo */}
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
                            <div className="flex h-full items-center justify-center text-xs text-muted-foreground">
                                No photo
                            </div>
                        )}
                    </div>

                    {/* Identity */}
                    <div className="min-w-0 space-y-1">
                        <p className="text-base font-semibold">
                            {vehicle.plateNo || "—"}
                        </p>

                        <p className="break-words text-sm text-muted-foreground">
                            {vehicleDescription || "—"}
                        </p>
                    </div>
                </div>

                {/* Vehicle Specifications */}
                <div className="border-t pt-4 space-y-3">
                    <h4 className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                        Vehicle Specifications
                    </h4>

                    <div className="grid grid-cols-1 gap-x-6 gap-y-3 sm:grid-cols-2 xl:grid-cols-3">
                        {specifications.map((item) => (
                            <InfoItem
                                key={item.label}
                                label={item.label}
                                value={item.value}
                            />
                        ))}
                    </div>
                </div>

                {/* Identification */}
                <div className="border-t pt-4 space-y-3">
                    <h4 className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                        Identification
                    </h4>

                    <div className="grid grid-cols-1 gap-x-6 gap-y-3 sm:grid-cols-2 xl:grid-cols-3">
                        {identification.map((item) => (
                            <InfoItem
                                key={item.label}
                                label={item.label}
                                value={item.value}
                            />
                        ))}
                    </div>
                </div>

                {/* Ownership */}
                <div className="border-t pt-4 space-y-3">
                    <h4 className="text-xs font-semibold uppercase tracking-wide text-muted-foreground">
                        Ownership
                    </h4>

                    <div className="grid grid-cols-1 gap-x-6 gap-y-3 sm:grid-cols-2 xl:grid-cols-3">
                        {ownership.map((item) => (
                            <InfoItem
                                key={item.label}
                                label={item.label}
                                value={item.value}
                            />
                        ))}
                    </div>
                </div>
            </section>

            {/* Vehicle Photo Preview */}
            <Dialog
                open={previewOpen}
                onOpenChange={setPreviewOpen}
            >
                <DialogContent
                    className="w-fit max-w-[95vw] border-none bg-black p-2 sm:max-w-[95vw]"
                >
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
