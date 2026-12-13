
import { formatDateTime } from "../../../../utils/date-utils";

interface InspectionInformationSectionProps {
    inspectionFormName: string | null;
    scheduleAt: string | null;
    inspectorName: string | null;
    assignedAt: string | null;
    submittedAt: string | null;
    contactPerson: string | null;
    contactPhone: string | null;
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
                {value || "—"}
            </p>
        </div>
    );
}

export default function InspectionInformationSection({
    inspectionFormName,
    scheduleAt,
    inspectorName,
    assignedAt,
    submittedAt,
    contactPerson,
    contactPhone,
}: InspectionInformationSectionProps) {
    const items = [
        {
            label: "Inspection Form",
            value: inspectionFormName || "—",
        },
        {
            label: "Inspection Date",
            value: scheduleAt ? formatDateTime(scheduleAt) : "—",
        },
        {
            label: "Inspector",
            value: inspectorName || "—",
        },
        {
            label: "Contact Person",
            value: contactPerson || "—",
        },
        {
            label: "Contact Phone",
            value: contactPhone || "—",
        },
        {
            label: "Assigned At",
            value: assignedAt ? formatDateTime(assignedAt) : "—",
        },
        {
            label: "Submitted At",
            value: submittedAt ? formatDateTime(submittedAt) : "—",
        },
    ];

    return (
        <section className="rounded-xl border bg-card p-4 space-y-4">
            {/* Header */}
            <h3 className="font-semibold">
                Inspection Information
            </h3>

            {/* Inspection Details */}
            <div className="grid grid-cols-1 gap-x-6 gap-y-3 sm:grid-cols-2 xl:grid-cols-3">
                {items.map((item) => (
                    <InfoItem
                        key={item.label}
                        label={item.label}
                        value={item.value}
                    />
                ))}
            </div>
        </section>
    );
}
