
import type { Customer } from "../../../../types/base";

interface InspectionCustomerSectionProps {
    customer: Customer;
}

function InfoItem({
    label,
    value,
    fullWidth = false,
}: {
    label: string;
    value: string;
    fullWidth?: boolean;
}) {
    return (
        <div
            className={`min-w-0 space-y-0.5 ${fullWidth ? "sm:col-span-2 xl:col-span-3" : ""
                }`}
        >
            <p className="text-xs text-muted-foreground">
                {label}
            </p>

            <p className="break-words text-sm font-medium">
                {value || "—"}
            </p>
        </div>
    );
}

export default function InspectionCustomerSection({
    customer,
}: InspectionCustomerSectionProps) {
    const items = [
        {
            label: "Name",
            value: customer.customerName,
        },
        {
            label: "Customer Code",
            value: customer.customerCode,
        },
        {
            label: "Customer Type",
            value: customer.customerType,
        },
        {
            label: "Email",
            value: customer.email || "—",
        },
        {
            label: "Phone",
            value: customer.phone || "—",
        },
        {
            label: "Address",
            value: customer.address || "—",
            fullWidth: true,
        },
    ];

    return (
        <section className="rounded-xl border bg-card p-4 space-y-4">
            {/* Header */}
            <h3 className="font-semibold">
                Customer Information
            </h3>

            {/* Customer Details */}
            <div className="grid grid-cols-1 gap-x-6 gap-y-3 sm:grid-cols-2 xl:grid-cols-3">
                {items.map((item) => (
                    <InfoItem
                        key={item.label}
                        label={item.label}
                        value={item.value}
                        fullWidth={item.fullWidth}
                    />
                ))}
            </div>
        </section>
    );
}
