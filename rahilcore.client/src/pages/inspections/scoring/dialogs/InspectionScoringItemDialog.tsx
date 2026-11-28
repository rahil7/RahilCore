import { useEffect, useMemo, useState } from "react";
import type { InspectionScoringItem } from "../../../../types/inspection";

import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "../../../../components/ui/dialog";

import { Button } from "../../../../components/ui/button";
import { Textarea } from "../../../../components/ui/textarea";

import {
    ImagePlus,
    X,
    Check,
    Loader2,
} from "lucide-react";

export interface InspectionScoringItemUpdateRequest {
    value: string;
    note: string | null;
    photos: File[];
}

interface InspectionScoringItemDialogProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    item: InspectionScoringItem | null;
    onSubmit: (
        itemId: number,
        request: InspectionScoringItemUpdateRequest
    ) => Promise<void>;
}

interface SelectedPhotoPreviewProps {
    file: File;
    onRemove: () => void;
    disabled?: boolean;
}

function SelectedPhotoPreview({
    file,
    onRemove,
    disabled,
}: SelectedPhotoPreviewProps) {
    const previewUrl = useMemo(
        () => URL.createObjectURL(file),
        [file]
    );

    useEffect(() => {
        return () => URL.revokeObjectURL(previewUrl);
    }, [previewUrl]);

    return (
        <div className="group relative overflow-hidden rounded-lg border">
            {/* Image */}
            {previewUrl && (
                <img
                    src={previewUrl}
                    alt={file.name}
                    className="aspect-square w-full object-cover"
                />
            )}

            {/* Remove Button */}
            <button
                type="button"
                disabled={disabled}
                onClick={onRemove}
                className="absolute right-2 top-2 flex h-7 w-7 items-center justify-center rounded-full bg-black/60 text-white transition-colors hover:bg-destructive disabled:opacity-50"
                title="Remove photo"
            >
                <X className="h-4 w-4" />
            </button>

            {/* File Name */}
            <div className="bg-background px-2 py-1.5">
                <p className="truncate text-xs" title={file.name}>
                    {file.name}
                </p>
            </div>
        </div>
    );
}

export default function InspectionScoringItemDialog({
    open,
    onOpenChange,
    item,
    onSubmit,
}: InspectionScoringItemDialogProps) {
    const [value, setValue] = useState(item?.value ?? "");
    const [note, setNote] = useState(item?.note ?? "");
    const [photos, setPhotos] = useState<File[]>([]);
    const [saving, setSaving] = useState(false);

    const existingPhotoCount = item?.photos?.length ?? 0;
    const totalPhotoCount = existingPhotoCount + photos.length;

    const isValid =
        (!item?.isRequired || !!value) &&
        (!item?.isRequiredPhoto || totalPhotoCount > 0);

    const handlePhotoChange = (
        event: React.ChangeEvent<HTMLInputElement>
    ) => {
        const selectedFiles = Array.from(event.target.files ?? []);

        if (selectedFiles.length > 0) {
            setPhotos((prev) => [...prev, ...selectedFiles]);
        }

        // Allow selecting the same file again
        event.target.value = "";
    };

    const handleRemovePhoto = (index: number) => {
        setPhotos((prev) => prev.filter((_, i) => i !== index));
    };

    const handleSave = async () => {
        if (!item || !isValid || saving) return;

        try {
            setSaving(true);

            await onSubmit(item.id, {
                value,
                note: note.trim() || null,
                photos,
            });

            onOpenChange(false);
        } finally {
            setSaving(false);
        }
    };

    if (!item) return null;

    return (
        <Dialog open={open} onOpenChange={onOpenChange}>
            <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-lg">
                {/* Header */}
                <DialogHeader>
                    <DialogTitle>{item.name}</DialogTitle>

                    {item.description && (
                        <DialogDescription>
                            {item.description}
                        </DialogDescription>
                    )}
                </DialogHeader>

                <div className="space-y-5 py-2">
                    {/* Inspection Result */}
                    <div className="space-y-2">
                        <div className="flex items-center justify-between gap-2">
                            <label className="text-sm font-medium">
                                Inspection Result
                            </label>

                            {item.isRequired && (
                                <span className="text-xs text-destructive">
                                    Required
                                </span>
                            )}
                        </div>

                        <div className="grid grid-cols-1 gap-2 sm:grid-cols-2 lg:grid-cols-3">
                            {item.options.map((option) => {
                                const selected = value === option.value;

                                return (
                                    <button
                                        key={option.value}
                                        type="button"
                                        disabled={saving}
                                        onClick={() => setValue(option.value)}
                                        className={`flex min-h-10 w-full items-center justify-between gap-2 rounded-lg border px-3 py-2 text-sm transition-colors ${selected
                                                ? "border-primary bg-primary/5 text-primary"
                                                : "hover:bg-muted"
                                            }`}
                                    >
                                        <span className="text-left">{option.label}</span>

                                        {selected && (
                                            <Check className="h-4 w-4 shrink-0" />
                                        )}
                                    </button>
                                );
                            })}
                        </div>
                    </div>

                    {/* Note */}
                    {item.haveNote && (
                        <div className="space-y-2">
                            <label className="text-sm font-medium">
                                Note
                            </label>

                            <Textarea
                                value={note}
                                onChange={(event) =>
                                    setNote(event.target.value)
                                }
                                placeholder="Enter inspection note..."
                                rows={3}
                                disabled={saving}
                                className="resize-y"
                            />
                        </div>
                    )}

                    {item.havePhoto && (
                        <div className="space-y-3">
                            <div className="flex items-center justify-between gap-2">
                                <label className="text-sm font-medium">
                                    Photos
                                </label>

                                {item.isRequiredPhoto && (
                                    <span className="text-xs text-destructive">
                                        Required
                                    </span>
                                )}
                            </div>

                            {/* Existing Photos */}
                            {existingPhotoCount > 0 && (
                                <div className="rounded-md bg-muted/40 px-3 py-2 text-sm text-muted-foreground">
                                    {existingPhotoCount} existing{" "}
                                    {existingPhotoCount === 1 ? "photo" : "photos"}
                                </div>
                            )}

                            {/* Upload */}
                            <label
                                className={`flex cursor-pointer flex-col items-center justify-center gap-2 rounded-lg border border-dashed p-6 text-center transition-colors ${saving
                                        ? "pointer-events-none opacity-50"
                                        : "hover:bg-muted/50"
                                    }`}
                            >
                                <ImagePlus className="h-6 w-6 text-muted-foreground" />

                                <span className="text-sm font-medium">
                                    Add photos
                                </span>

                                <span className="text-xs text-muted-foreground">
                                    Select multiple images
                                </span>

                                <input
                                    type="file"
                                    accept="image/*"
                                    multiple
                                    disabled={saving}
                                    className="hidden"
                                    onChange={handlePhotoChange}
                                />
                            </label>

                            {/* New Photo Preview */}
                            {photos.length > 0 && (
                                <div className="grid grid-cols-2 gap-3 sm:grid-cols-3">
                                    {photos.map((photo, index) => (
                                        <SelectedPhotoPreview
                                            key={`${photo.name}-${photo.size}-${index}`}
                                            file={photo}
                                            onRemove={() =>
                                                handleRemovePhoto(index)
                                            }
                                            disabled={saving}
                                        />
                                    ))}
                                </div>
                            )}

                            {/* Photo Count */}
                            {totalPhotoCount > 0 && (
                                <p className="text-xs text-muted-foreground">
                                    {totalPhotoCount}{" "}
                                    {totalPhotoCount === 1 ? "photo" : "photos"} total
                                </p>
                            )}
                        </div>
                    )}
                </div>

                {/* Footer */}
                <DialogFooter className="flex-row justify-end gap-2">
                    <Button
                        type="button"
                        variant="outline"
                        disabled={saving}
                        onClick={() => onOpenChange(false)}
                    >
                        Cancel
                    </Button>

                    <Button
                        type="button"
                        disabled={!isValid || saving}
                        onClick={handleSave}
                    >
                        {saving && (
                            <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                        )}
                        {saving ? "Saving..." : "Save"}
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    );
}