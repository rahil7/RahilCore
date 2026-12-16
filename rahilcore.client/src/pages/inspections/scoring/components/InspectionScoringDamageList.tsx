
import { useState } from "react";
import { ImageIcon, Pencil } from "lucide-react";

import type { InspectionScoringDamage } from "../../../../types/inspection";
import type { FileAccess } from "../../../../types/file";

import InspectionScoringPhotoDialog from "../dialogs/InspectionScoringPhotoDialog";
import { Button } from "../../../../components/ui/button";

interface InspectionScoringDamageListProps {
    damages: InspectionScoringDamage[];
    readOnly?: boolean;
    onEdit?: (damage: InspectionScoringDamage) => void;
}

const MAX_VISIBLE_PHOTOS = 5;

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

export default function InspectionScoringDamageList({
    damages,
    readOnly = false,
    onEdit,
}: InspectionScoringDamageListProps) {
    const [selectedPhoto, setSelectedPhoto] =
        useState<FileAccess | null>(null);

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
        <>
            <div className="overflow-hidden rounded-lg border">
                {damages.map((damage, index) => {
                    const source =
                        sourceTypeConfig[damage.sourceType] ?? {
                            label: damage.sourceType,
                            className:
                                "border-slate-200 bg-slate-100 text-slate-700",
                        };

                    const photos = damage.photos ?? [];

                    const visiblePhotos = photos.slice(
                        0,
                        MAX_VISIBLE_PHOTOS
                    );

                    const remainingPhotos = Math.max(
                        0,
                        photos.length - MAX_VISIBLE_PHOTOS
                    );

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
                                </div>

                                {/* Edit Button */}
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

                            {/* Damage Note ID / Name */}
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

                            {/* Photos */}
                            {photos.length > 0 ? (
                                <div className="flex flex-wrap gap-2">
                                    {visiblePhotos.map(
                                        (photo, photoIndex) => {
                                            const isLastVisible =
                                                photoIndex ===
                                                MAX_VISIBLE_PHOTOS - 1 &&
                                                remainingPhotos > 0;

                                            return (
                                                <button
                                                    key={`${photo.fileName}-${photoIndex}`}
                                                    type="button"
                                                    onClick={() =>
                                                        setSelectedPhoto(photo)
                                                    }
                                                    title={photo.fileName}
                                                    className="
                                                        group relative
                                                        h-20 w-20
                                                        overflow-hidden
                                                        rounded-md border
                                                        bg-muted
                                                        transition
                                                        hover:ring-2
                                                        hover:ring-primary
                                                    "
                                                >
                                                    <img
                                                        src={photo.url}
                                                        alt={photo.fileName}
                                                        loading="lazy"
                                                        className="
                                                            h-full w-full
                                                            object-cover
                                                            transition-transform
                                                            group-hover:scale-105
                                                        "
                                                    />

                                                    {isLastVisible && (
                                                        <div className="
                                                            absolute inset-0
                                                            flex items-center
                                                            justify-center
                                                            bg-black/60
                                                            text-sm font-semibold
                                                            text-white
                                                        ">
                                                            +{remainingPhotos}
                                                        </div>
                                                    )}
                                                </button>
                                            );
                                        }
                                    )}
                                </div>
                            ) : (
                                <div className="flex items-center gap-1.5 text-xs text-muted-foreground">
                                    <ImageIcon className="h-3.5 w-3.5" />
                                    No photos attached
                                </div>
                            )}
                        </div>
                    );
                })}
            </div>

            {/* Photo Preview */}
            <InspectionScoringPhotoDialog
                key={selectedPhoto?.url ?? "closed"}
                open={!!selectedPhoto}
                photo={selectedPhoto}
                onOpenChange={(open) => {
                    if (!open) {
                        setSelectedPhoto(null);
                    }
                }}
            />
        </>
    );
}
