import { Link } from "react-router-dom";
import { CalendarDays, CarFront, Palette } from "lucide-react";
import type { InspectionScoringResponse } from "../../../../types/inspection";
import StatusBadge from "../../../../components/shared/StatusBadge";
import { inspectionStatusConfig } from "../../../../config/status-config";

interface InspectionScoringHeaderProps {
    scoring: InspectionScoringResponse;
}

export default function InspectionScoringHeader({
    scoring,
}: InspectionScoringHeaderProps) {
    const vehicle = scoring.vehicle;

    const vehicleDescription = [
        vehicle?.brand,
        vehicle?.model,
        vehicle?.variant,
        vehicle?.yearOfManufacture,
    ]
        .filter((part) => part != null && String(part).trim() !== "")
        .join(" · ");

    return (
        <div className="rounded-xl border bg-card p-5 space-y-5">
            {/* Header */}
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
            <div className="flex items-center gap-3 border-t pt-5">
                <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-muted">
                    <CarFront className="h-6 w-6 text-muted-foreground" />
                </div>

                <div className="min-w-0 space-y-1">
                    <p className="font-semibold">
                        {vehicle?.plateNo || "—"}
                    </p>

                    <p className="break-words text-sm text-muted-foreground">
                        {vehicleDescription || "—"}
                    </p>
                </div>
            </div>

            {/* Vehicle Details */}
            <div className="grid gap-x-8 gap-y-5 border-t pt-5 sm:grid-cols-2">
                <InfoItem
                    icon={<CalendarDays className="h-4 w-4" />}
                    label="Year of Manufacture"
                    value={vehicle?.yearOfManufacture?.toString() ?? "—"}
                />

                <InfoItem
                    icon={<Palette className="h-4 w-4" />}
                    label="Exterior Color"
                    value={vehicle?.exteriorColor || "—"}
                />
            </div>
        </div>
    );
}

interface InfoItemProps {
    icon: React.ReactNode;
    label: string;
    value: string;
}

function InfoItem({ icon, label, value }: InfoItemProps) {
    return (
        <div className="min-w-0 space-y-1.5">
            <div className="flex items-center gap-2 text-muted-foreground">
                {icon}
                <span className="text-sm">{label}</span>
            </div>

            <p className="break-words text-sm font-medium">{value}</p>
        </div>
    );
}