import { useRef, useState } from "react";
import { toast } from "sonner";
import { inspectionService } from "../../../../services/inspection-service";
import { Button } from "@base-ui/react";
import { canApproveScoring } from "../../../../contexts/auth-permissions";

interface InspectionSendReport {
    isSent: boolean;
    sentAt: string | null;
    sentBy: string | null;
    recipientEmail: string | null;
    resendRecipientEmail: string | null;
}

interface FileAccess {
    url: string;
    fileName: string;
    fileType: string;
    fileSize: number;
}

interface InspectionReportSectionProps {
    inspectionId: number;
    sendReport: InspectionSendReport | null;
    userLevel: string | undefined;
    report: FileAccess | null;
    certificate: FileAccess | null;
    onRefresh: () => Promise<void>;
}

function formatDateTime(value: string | null) {
    if (!value) return "-";

    const date = new Date(value);
    if (Number.isNaN(date.getTime())) return value;

    return new Intl.DateTimeFormat("id-ID", {
        dateStyle: "medium",
        timeStyle: "short",
    }).format(date);
}

export default function InspectionReportSection({
    inspectionId,
    sendReport,
    userLevel,
    report,
    certificate,
    onRefresh,
}: InspectionReportSectionProps) {
    const [sending, setSending] = useState(false);
    const [confirmOpen, setConfirmOpen] = useState(false);
    const [sendMode, setSendMode] = useState<"send" | "resend">("send");
    const [previewing, setPreviewing] = useState<"report" | "certificate" | null>(null);
    const sendingRef = useRef(false);
    const previewingRef = useRef(false);
    const canSendReport = canApproveScoring(userLevel);

    const handlePreview = async (type: "report" | "certificate") => {
        if (previewingRef.current) return;

        // Open the tab synchronously within the click event to avoid popup blocking.
        const previewWindow = window.open("about:blank", "_blank");
        if (!previewWindow) {
            toast.error("Please allow pop-ups to preview the document.");
            return;
        }

        previewWindow.opener = null;
        previewingRef.current = true;
        setPreviewing(type);

        try {
            const blob = type === "report"
                ? await inspectionService.downloadReport(inspectionId)
                : await inspectionService.downloadCertificate(inspectionId);

            const pdfBlob = blob.type === "application/pdf"
                ? blob
                : new Blob([blob], { type: "application/pdf" });
            const objectUrl = URL.createObjectURL(pdfBlob);

            previewWindow.location.href = objectUrl;

            // Keep the object URL alive while the new tab loads the PDF.
            window.setTimeout(() => URL.revokeObjectURL(objectUrl), 5 * 60 * 1000);
        } catch (error) {
            previewWindow.close();
            console.error(`Failed to preview ${type}:`, error);
            toast.error(
                error instanceof Error
                    ? error.message
                    : `Failed to preview ${type}.`
            );
        } finally {
            previewingRef.current = false;
            setPreviewing(null);
        }
    };

    const handleSendReport = async () => {
        if (sendingRef.current) return;

        sendingRef.current = true;
        setConfirmOpen(false);
        setSending(true);

        try {
            const response = await inspectionService.sendReport(inspectionId);

            if (!response.success) {
                throw new Error(response.message || "Failed to send inspection report.");
            }

            toast.success(response.message || "Inspection report email sent successfully.");

            try {
                await onRefresh();
            } catch (refreshError) {
                console.error("Report sent, but failed to refresh inspection detail:", refreshError);
                toast.error("Report sent successfully, but the detail could not be refreshed.");
            }
        } catch (error) {
            console.error("Failed to send inspection report:", error);
            toast.error(
                error instanceof Error
                    ? error.message
                    : "Failed to send inspection report."
            );
        } finally {
            sendingRef.current = false;
            setSending(false);
        }
    };

    const isSent = sendReport?.isSent === true;

    const handleOpenSendConfirmation = () => {
        if (sendingRef.current) return;
        setSendMode(isSent ? "resend" : "send");
        setConfirmOpen(true);
    };

    return (
        <section className="rounded-lg border bg-card">
            <div className="border-b px-4 py-3">
                <h2 className="font-semibold">Laporan Inspeksi</h2>
                <p className="mt-1 text-sm text-muted-foreground">
                    Lihat dokumen inspeksi dan kelola pengiriman laporan.
                </p>
            </div>

            <div className="space-y-4 p-4">
                <div className="flex flex-col gap-3 rounded-md border p-3 sm:flex-row sm:items-center sm:justify-between">
                    <div className="min-w-0 space-y-1">
                        <div className="flex flex-wrap items-center gap-2">
                            <p className="text-sm font-medium">Email Laporan</p>
                            <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${isSent
                                ? "bg-emerald-50 text-emerald-700 dark:bg-emerald-950 dark:text-emerald-300"
                                : "bg-muted text-muted-foreground"
                                }`}>
                                {isSent ? "Sent" : "Not Sent"}
                            </span>
                        </div>
                        {isSent ? (
                            <div className="space-y-0.5 text-xs text-muted-foreground">
                                <p>Sent at: {formatDateTime(sendReport?.sentAt ?? null)}</p>
                                <p>Sent by: {sendReport?.sentBy || "-"}</p>
                                {sendReport?.recipientEmail && (
                                    <p>Recipient: {sendReport.recipientEmail}</p>
                                )}
                            </div>
                        ) : (
                            <p className="text-xs text-muted-foreground">
                                The inspection report has not been emailed yet.
                            </p>
                        )}
                    </div>

                    <Button
                        type="button"
                        onClick={handleOpenSendConfirmation}
                        disabled={sending || !report || !canSendReport}
                        className="inline-flex shrink-0 items-center justify-center rounded-md bg-primary px-3 py-2 text-sm font-medium text-primary-foreground transition-colors hover:bg-primary/90 disabled:pointer-events-none disabled:opacity-50"
                    >
                        {sending
                            ? (isSent ? "Resending..." : "Sending...")
                            : (isSent ? "Resend Report" : "Send Report")}
                    </Button>
                </div>

                <div className="grid grid-cols-1 gap-3 sm:grid-cols-2">
                    <div className="flex min-w-0 items-center justify-between gap-3 rounded-md border p-3">
                        <div className="min-w-0">
                            <p className="text-sm font-medium">Inspection Report</p>
                            <p className="truncate text-xs text-muted-foreground">
                                {report?.fileName || "Report document unavailable"}
                            </p>
                        </div>
                        <button
                            type="button"
                            onClick={() => void handlePreview("report")}
                            disabled={!report || previewing !== null}
                            className="shrink-0 rounded-md border px-3 py-2 text-sm font-medium transition-colors hover:bg-muted disabled:pointer-events-none disabled:opacity-50"
                        >
                            {previewing === "report" ? "Opening..." : "Preview"}
                        </button>
                    </div>

                    <div className="flex min-w-0 items-center justify-between gap-3 rounded-md border p-3">
                        <div className="min-w-0">
                            <p className="text-sm font-medium">Certificate</p>
                            <p className="truncate text-xs text-muted-foreground">
                                {certificate?.fileName || "Certificate unavailable"}
                            </p>
                        </div>
                        <button
                            type="button"
                            onClick={() => void handlePreview("certificate")}
                            disabled={!certificate || previewing !== null}
                            className="shrink-0 rounded-md border px-3 py-2 text-sm font-medium transition-colors hover:bg-muted disabled:pointer-events-none disabled:opacity-50"
                        >
                            {previewing === "certificate" ? "Opening..." : "Preview"}
                        </button>
                    </div>
                </div>
            </div>

            {/* Send / Resend confirmation dialog */}
            {confirmOpen && (
                <div
                    className="fixed inset-0 z-50 flex items-center justify-center bg-black/50 p-4"
                    role="presentation"
                    onMouseDown={(event) => {
                        if (event.target === event.currentTarget) {
                            setConfirmOpen(false);
                        }
                    }}
                >
                    <div
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="send-report-dialog-title"
                        aria-describedby="send-report-dialog-description"
                        className="w-full max-w-md rounded-lg border bg-card p-5 shadow-xl"
                    >
                        <h3 id="send-report-dialog-title" className="text-lg font-semibold">
                            {sendMode === "resend"
                                ? "Resend Inspection Report?"
                                : "Send Inspection Report?"}
                        </h3>

                        <p
                            id="send-report-dialog-description"
                            className="mt-2 text-sm text-muted-foreground"
                        >
                            {sendMode === "resend"
                                ? "This inspection report has already been sent. Do you want to send it again to the customer?"
                                : "Are you sure you want to send this inspection report to the customer?"}
                        </p>

                        {sendReport?.resendRecipientEmail && (
                            <div className="mt-3 rounded-md bg-muted px-3 py-2 text-sm">
                                <span className="text-muted-foreground">Recipient: </span>
                                <span className="font-medium">{sendReport.resendRecipientEmail}</span>
                            </div>
                        )}

                        <div className="mt-5 flex justify-end gap-2">
                            <button
                                type="button"
                                onClick={() => setConfirmOpen(false)}
                                className="rounded-md border px-3 py-2 text-sm font-medium transition-colors hover:bg-muted"
                            >
                                Cancel
                            </button>
                            <button
                                type="button"
                                onClick={() => void handleSendReport()}
                                className="rounded-md bg-primary px-3 py-2 text-sm font-medium text-primary-foreground transition-colors hover:bg-primary/90"
                            >
                                {sendMode === "resend" ? "Resend Report" : "Send Report"}
                            </button>
                        </div>
                    </div>
                </div>
            )}

            {/* Non-dismissible waiting dialog while the email request is in progress */}
            {sending && (
                <div
                    className="fixed inset-0 z-[60] flex items-center justify-center bg-black/50 p-4"
                    role="presentation"
                >
                    <div
                        role="dialog"
                        aria-modal="true"
                        aria-labelledby="sending-report-dialog-title"
                        aria-describedby="sending-report-dialog-description"
                        className="flex w-full max-w-sm flex-col items-center rounded-lg border bg-card p-6 text-center shadow-xl"
                    >
                        <span
                            className="mb-4 inline-flex h-10 w-10 animate-spin rounded-full border-4 border-muted border-t-primary"
                            aria-hidden="true"
                        />
                        <h3 id="sending-report-dialog-title" className="text-base font-semibold">
                            {sendMode === "resend"
                                ? "Resending Inspection Report"
                                : "Sending Inspection Report"}
                        </h3>
                        <p
                            id="sending-report-dialog-description"
                            className="mt-2 text-sm text-muted-foreground"
                        >
                            Please wait while the inspection report is being sent to the customer.
                        </p>
                    </div>
                </div>
            )}
        </section>
    );
}
