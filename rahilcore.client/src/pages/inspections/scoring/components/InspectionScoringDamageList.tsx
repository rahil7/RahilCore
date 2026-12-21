
import { useEffect, useState } from "react";
import { ImageIcon, Loader2, Pencil } from "lucide-react";

import type { InspectionScoringDamage } from "../../../../types/inspection";
import type { FileAccess } from "../../../../types/file";

import { Button } from "../../../../components/ui/button";
import { inspectionService } from "../../../../services/inspection-service";

import InspectionScoringPhotoDialog from "../dialogs/InspectionScoringPhotoDialog";

interface InspectionScoringDamageListProps {
    inspectionId: number;
    damages: InspectionScoringDamage[];
    readOnly?: boolean;
    onEdit?: (damage: InspectionScoringDamage) => void;
}

const sourceTypeConfig: Record<
    string,
    { label: string; className: string }
> = {
    INSPECTION_ITEM: {
        label: "Inspection Item",
        className: "border-blue-200 bg-blue-50 text-blue-700",
    },
    MANUAL: {
        label: "Manual",
        className: "border-slate-200 bg-slate-100 text-slate-700",
    },
};

const statusConfig = {
    active: {
        label: "Active",
        className: "border-amber-200 bg-amber-50 text-amber-700",
    },
    repaired: {
        label: "Repaired",
        className: "border-green-200 bg-green-50 text-green-700",
    },
};

export default function InspectionScoringDamageList({
    inspectionId,
    damages,
    readOnly = false,
    onEdit,
}: InspectionScoringDamageListProps) {
    if (damages.length === 0) {
        return (
            <div className="rounded-lg border border-dashed py-12 text-center">
                <ImageIcon className="mx-auto mb-2 h-8 w-8 text-muted-foreground" />

                <p className="text-sm font-medium">
                    No damages found
                </p>

                <p className="mt-1 text-xs text-muted-foreground">
                    There are no recorded damages for this inspection.
                </p>
            </div>
        );
    }

    return (
        <div className="overflow-hidden rounded-lg border">
            {damages.map((damage, index) => {
                const status = damage.isActive
                    ? statusConfig.active
                    : statusConfig.repaired;

                const source =
                    sourceTypeConfig[damage.sourceType] ?? {
                        label: damage.sourceType,
                        className:
                            "border-slate-200 bg-slate-100 text-slate-700",
                    };

                return (
                    <div
                        key={damage.id}
                        className={`space-y-3 p-4 ${index !== damages.length - 1
                                ? "border-b"
                                : ""
                            }`}
                    >
                        {/* Title and Source */}
                        <div className="flex items-center justify-between gap-3">
                            <div className="flex flex-wrap items-center gap-2">
                                <h4 className="text-sm font-medium">
                                    {damage.formItemName || "Unnamed Item"}
                                </h4>

                                <span
                                    className={`inline-flex items-center rounded-full border px-2 py-0.5 text-[10px] font-medium ${source.className}`}
                                >
                                    {source.label}
                                </span>

                                <span
                                    className={`inline-flex items-center rounded-full border px-2 py-0.5 text-[10px] font-medium ${status.className}`}
                                >
                                    {status.label}
                                </span>
                            </div>

                            {!readOnly && (
                                <Button
                                    type="button"
                                    variant="outline"
                                    size="sm"
                                    onClick={() => onEdit?.(damage)}
                                >
                                    <Pencil className="h-3.5 w-3.5" />
                                    Edit
                                </Button>
                            )}
                        </div>

                        {/* Area */}
                        {damage.damageAreaName != null && (
                            <div className="text-xs text-muted-foreground">
                                <span className="font-medium text-foreground">
                                    Area:
                                </span>{" "}
                                {damage.damageAreaName}
                            </div>
                        )}

                        {/* Damage Note */}
                        {(damage.noteId || damage.noteName) && (
                            <div className="text-xs text-muted-foreground">
                                <span className="font-medium text-foreground">
                                    Damage Note:
                                </span>{" "}
                                {damage.noteName}
                            </div>
                        )}

                        {/* Note */}
                        {damage.note ? (
                            <p className="whitespace-pre-wrap text-sm leading-relaxed text-muted-foreground">
                                {damage.note}
                            </p>
                        ) : (
                            <p className="text-xs italic text-muted-foreground">
                                No additional details.
                            </p>
                        )}

                        {/* Photo */}
                        {damage.photos?.[0] && (
                            <DamagePhotoPreview
                                inspectionId={inspectionId}
                                damageId={damage.id}
                                photo={damage.photos[0]}
                                itemName={damage.formItemName ?? "Damage Photo"}
                            />
                        )}
                    </div>
                );
            })}
        </div>
    );
}

interface DamagePhotoPreviewProps {
    inspectionId: number;
    damageId: number;
    photo: FileAccess;
    itemName: string;
}

function DamagePhotoPreview({
    inspectionId,
    damageId,
    photo,
    itemName,
}: DamagePhotoPreviewProps) {
    const [previewUrl, setPreviewUrl] = useState<string | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(false);
    const [retryKey, setRetryKey] = useState(0);
    const [dialogOpen, setDialogOpen] = useState(false);

    useEffect(() => {
        let active = true;
        let objectUrl: string | null = null;

        const loadPhoto = async () => {
            try {
                const blob = await inspectionService.downloadDamagePhoto(
                    inspectionId,
                    damageId
                );

                if (!active) return;

                objectUrl = URL.createObjectURL(blob);
                setPreviewUrl(objectUrl);
            } catch (err) {
                if (!active) return;

                console.error(
                    "Failed to download damage photo:",
                    err
                );

                setError(true);
            } finally {
                if (active) {
                    setLoading(false);
                }
            }
        };

        void loadPhoto();

        return () => {
            active = false;

            if (objectUrl) {
                URL.revokeObjectURL(objectUrl);
            }
        };
    }, [inspectionId, damageId, retryKey]);

    const handleRetry = () => {
        setLoading(true);
        setError(false);
        setPreviewUrl(null);
        setRetryKey((prev) => prev + 1);
    };

    if (loading) {
        return (
            <div className="flex h-20 w-20 items-center justify-center rounded-md border bg-muted">
                <Loader2 className="h-4 w-4 animate-spin text-muted-foreground" />
            </div>
        );
    }

    if (error || !previewUrl) {
        return (
            <button
                type="button"
                onClick={handleRetry}
                className="
                    flex h-20 w-20 flex-col items-center justify-center
                    gap-1 rounded-md border border-dashed
                    bg-muted text-muted-foreground transition
                    hover:border-primary hover:text-primary
                "
                title="Retry loading photo"
            >
                <ImageIcon className="h-5 w-5" />
                <span className="text-[10px]">
                    Retry
                </span>
            </button>
        );
    }

    const previewPhoto: FileAccess = {
        ...photo,
        url: previewUrl,
    };

    return (
        <>
            {/* Thumbnail */}
            <button
                type="button"
                onClick={() => setDialogOpen(true)}
                title={`View ${photo.fileName}`}
                className="
                    group h-20 w-20 overflow-hidden
                    rounded-md border bg-muted
                    transition hover:ring-2 hover:ring-primary
                "
            >
                <img
                    src={previewUrl}
                    alt={photo.fileName}
                    loading="lazy"
                    className="
                        h-full w-full object-cover
                        transition-transform group-hover:scale-105
                    "
                />
            </button>

            {/* Photo Detail */}
            <InspectionScoringPhotoDialog
                key={previewUrl}
                open={dialogOpen}
                photo={previewPhoto}
                itemName={itemName}
                onOpenChange={setDialogOpen}
            />
        </>
    );
}
