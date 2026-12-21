
import { useEffect, useRef, useState } from "react";
import {
    ImagePlus,
    Loader2,
    RotateCcw,
    RotateCw,
} from "lucide-react";

import type {
    InspectionScoringDamage,
    DamageNote,
} from "../../../../types/inspection";

import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "../../../../components/ui/dialog";

import { Button } from "../../../../components/ui/button";
import { FormSelect } from "../../../../components/common/FormSelect";
import { FormTextarea } from "../../../../components/common/FormTextarea";
import { inspectionService } from "../../../../services/inspection-service";
import type { FilterOption } from "../../../../types/common";

export interface DamageFormData {
    damageAreaId: number;
    formItemId: number;
    damageNoteId: number;
    note: string;
    file: File | null;
    isActive: boolean;
}

interface InspectionScoringDamageDialogProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    inspectionId: number;
    damage: InspectionScoringDamage | null;
    onSubmit: (data: DamageFormData) => Promise<void>;
}

export default function InspectionScoringDamageDialog({
    open,
    onOpenChange,
    inspectionId,
    damage,
    onSubmit,
}: InspectionScoringDamageDialogProps) {
    return (
        <DamageForm
            key={`${damage?.id ?? "new"}-${open}`}
            open={open}
            onOpenChange={onOpenChange}
            inspectionId={inspectionId}
            damage={damage}
            onSubmit={onSubmit}
        />
    );
}

interface DamageFormProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    inspectionId: number;
    damage: InspectionScoringDamage | null;
    onSubmit: (data: DamageFormData) => Promise<void>;
}

function DamageForm({
    open,
    onOpenChange,
    inspectionId,
    damage,
    onSubmit,
}: DamageFormProps) {
    const fileInputRef = useRef<HTMLInputElement>(null);
    const blobUrlRef = useRef<string | null>(null);

    const existingPhoto = damage?.photos?.[0] ?? null;

    const [damageAreas, setDamageAreas] = useState<FilterOption[]>([]);
    const [damageNotes, setDamageNotes] = useState<DamageNote[]>([]);
    const [itemOptions, setItemOptions] = useState<FilterOption[]>([]);

    const [areaId, setAreaId] = useState(
        damage?.damageAreaId ? String(damage.damageAreaId) : ""
    );

    const [itemId, setItemId] = useState(
        damage?.formItemId ? String(damage.formItemId) : ""
    );

    const [damageNoteId, setDamageNoteId] = useState(
        damage?.noteId ? String(damage.noteId) : ""
    );

    const [note, setNote] = useState(damage?.note ?? "");

    const [isActive, setIsActive] = useState(
        damage?.isActive ?? true
    );

    // Existing photo is loaded from the API, not directly from S3.
    const [previewUrl, setPreviewUrl] = useState("");

    const [selectedFile, setSelectedFile] = useState<File | null>(null);
    const [rotation, setRotation] = useState(0);

    const [loadingPhoto, setLoadingPhoto] = useState(
        damage !== null
    );

    const [loadingOptions, setLoadingOptions] = useState(false);
    const [loadingItems, setLoadingItems] = useState(false);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const isEdit = damage !== null;

    // Revoke generated Object URL when the dialog is unmounted.
    useEffect(() => {
        return () => {
            if (blobUrlRef.current) {
                URL.revokeObjectURL(blobUrlRef.current);
                blobUrlRef.current = null;
            }
        };
    }, []);

    // Download existing damage photo through the API.
    useEffect(() => {
        if (!open || !damage || !existingPhoto) {
            return;
        }

        let active = true;

        const loadPhoto = async () => {
            try {
                const blob = await inspectionService.downloadDamagePhoto(
                    inspectionId,
                    damage.id
                );

                if (!active) return;

                const objectUrl = URL.createObjectURL(blob);

                blobUrlRef.current = objectUrl;
                setPreviewUrl(objectUrl);
            } catch (err) {
                if (!active) return;

                setError(
                    err instanceof Error
                        ? err.message
                        : "Failed to load damage photo."
                );
            } finally {
                if (active) {
                    setLoadingPhoto(false);
                }
            }
        };

        void loadPhoto();

        return () => {
            active = false;
        };
    }, [open, inspectionId, damage, existingPhoto]);

    // Load damage options.
    useEffect(() => {
        if (!open) return;

        let active = true;

        const loadOptions = async () => {
            try {
                setLoadingOptions(true);
                setError(null);

                const response =
                    await inspectionService.getDamageOptions();

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message || "Failed to load damage options."
                    );
                }

                if (active) {
                    setDamageAreas(response.data.damageAreas);
                    setDamageNotes(response.data.damageNotes);
                }
            } catch (err) {
                if (active) {
                    setError(
                        err instanceof Error
                            ? err.message
                            : "Failed to load damage options."
                    );
                }
            } finally {
                if (active) {
                    setLoadingOptions(false);
                }
            }
        };

        void loadOptions();

        return () => {
            active = false;
        };
    }, [open]);

    // Load damage items based on selected area.
    useEffect(() => {
        if (!open || !areaId) return;

        let active = true;

        const loadItems = async () => {
            try {
                setLoadingItems(true);
                setError(null);

                const response =
                    await inspectionService.getDamageAreaItems(
                        inspectionId,
                        Number(areaId)
                    );

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message || "Failed to load damage items."
                    );
                }

                if (active) {
                    setItemOptions(response.data);
                }
            } catch (err) {
                if (active) {
                    setError(
                        err instanceof Error
                            ? err.message
                            : "Failed to load damage items."
                    );
                }
            } finally {
                if (active) {
                    setLoadingItems(false);
                }
            }
        };

        void loadItems();

        return () => {
            active = false;
        };
    }, [open, inspectionId, areaId]);

    const handleAreaChange = (value: string | null) => {
        setAreaId(value ?? "");
        setItemId("");
        setItemOptions([]);
        setError(null);
    };

    const handleRotate = (direction: "left" | "right") => {
        setRotation((prev) =>
            direction === "left" ? prev - 90 : prev + 90
        );

        setError(null);
    };

    const handleReplace = (
        event: React.ChangeEvent<HTMLInputElement>
    ) => {
        const file = event.target.files?.[0];

        if (!file) return;

        if (!file.type.startsWith("image/")) {
            setError("Please select a valid image file.");
            event.target.value = "";
            return;
        }

        // Release previous preview URL.
        if (blobUrlRef.current) {
            URL.revokeObjectURL(blobUrlRef.current);
            blobUrlRef.current = null;
        }

        const nextUrl = URL.createObjectURL(file);

        blobUrlRef.current = nextUrl;

        setPreviewUrl(nextUrl);
        setSelectedFile(file);
        setRotation(0);
        setError(null);

        event.target.value = "";
    };

    const loadImage = (src: string): Promise<HTMLImageElement> => {
        return new Promise((resolve, reject) => {
            const image = new Image();

            // Preview uses a Blob Object URL, so cross-origin access is not needed.
            image.onload = () => resolve(image);
            image.onerror = () =>
                reject(new Error("Failed to load image."));

            image.src = src;
        });
    };

    const createRotatedFile = async (): Promise<File> => {
        const image = await loadImage(previewUrl);

        const normalizedRotation =
            ((rotation % 360) + 360) % 360;

        const isQuarterTurn =
            normalizedRotation === 90 ||
            normalizedRotation === 270;

        const canvas = document.createElement("canvas");

        canvas.width = isQuarterTurn
            ? image.naturalHeight
            : image.naturalWidth;

        canvas.height = isQuarterTurn
            ? image.naturalWidth
            : image.naturalHeight;

        const context = canvas.getContext("2d");

        if (!context) {
            throw new Error("Unable to process image.");
        }

        context.translate(
            canvas.width / 2,
            canvas.height / 2
        );

        context.rotate(
            (normalizedRotation * Math.PI) / 180
        );

        context.drawImage(
            image,
            -image.naturalWidth / 2,
            -image.naturalHeight / 2
        );

        const mimeType =
            selectedFile?.type ||
            (/\.png$/i.test(existingPhoto?.fileName ?? "")
                ? "image/png"
                : /\.webp$/i.test(existingPhoto?.fileName ?? "")
                    ? "image/webp"
                    : "image/jpeg");

        const blob = await new Promise<Blob>((resolve, reject) => {
            canvas.toBlob(
                (result) => {
                    if (!result) {
                        reject(new Error("Failed to process image."));
                        return;
                    }

                    resolve(result);
                },
                mimeType,
                0.95
            );
        });

        const originalName =
            selectedFile?.name ??
            existingPhoto?.fileName ??
            "damage-photo.jpg";

        const fileName = originalName.replace(/\.[^.]+$/, "");

        const extension =
            mimeType === "image/png"
                ? ".png"
                : mimeType === "image/webp"
                    ? ".webp"
                    : ".jpg";

        return new File(
            [blob],
            `${fileName}${extension}`,
            {
                type: mimeType,
                lastModified: Date.now(),
            }
        );
    };

    const handleSubmit = async () => {
        if (saving) return;

        try {
            setError(null);

            if (!areaId && !isEdit) {
                throw new Error("Please select Damage Area.");
            }

            if (!itemId) {
                throw new Error("Please select Damage Item.");
            }

            if (!damageNoteId) {
                throw new Error("Please select Damage Note.");
            }

            if (!isEdit && !selectedFile) {
                throw new Error("Damage photo is required.");
            }

            if (isEdit && loadingPhoto && !selectedFile) {
                throw new Error("Please wait until the damage photo finishes loading.");
            }

            setSaving(true);

            let file: File | null = selectedFile;

            // Generate a new file only when rotation is applied.
            if (rotation % 360 !== 0) {
                file = await createRotatedFile();
            }

            await onSubmit({
                damageAreaId: Number(areaId),
                formItemId: Number(itemId),
                damageNoteId: Number(damageNoteId),
                note: note.trim(),
                file,
                isActive,
            });

            onOpenChange(false);
        } catch (err) {
            setError(
                err instanceof Error
                    ? err.message
                    : "Failed to save damage."
            );
        } finally {
            setSaving(false);
        }
    };

    const handleClose = () => {
        if (saving) return;
        onOpenChange(false);
    };

    return (
        <Dialog
            open={open}
            disablePointerDismissal
            onOpenChange={(nextOpen, eventDetails) => {
                if (!nextOpen && eventDetails.reason === "escape-key") {
                    eventDetails.cancel();
                    return;
                }

                if (!nextOpen) {
                    handleClose();
                }
            }}
        >
            <DialogContent className="max-h-[85vh] overflow-y-auto sm:max-w-xl">
                <DialogHeader>
                    <DialogTitle>
                        {isEdit ? "Edit Damage" : "Add Damage"}
                    </DialogTitle>

                    <DialogDescription>
                        {isEdit
                            ? "Update damage inspection details."
                            : "Add a new damage inspection record."}
                    </DialogDescription>
                </DialogHeader>

                <div className="space-y-4">
                    <FormSelect
                        label="Damage Area"
                        placeholder="Select damage area"
                        options={damageAreas.map((item) => ({
                            value: String(item.id),
                            label: item.name,
                        }))}
                        value={areaId}
                        onValueChange={handleAreaChange}
                        disabled={isEdit || saving || loadingOptions}
                    />

                    <FormSelect
                        label="Damage Item"
                        placeholder={
                            loadingItems
                                ? "Loading items..."
                                : "Select damage item"
                        }
                        options={itemOptions.map((item) => ({
                            value: String(item.id),
                            label: item.name,
                        }))}
                        value={itemId}
                        onValueChange={(value) => setItemId(value ?? "")}
                        disabled={
                            saving ||
                            loadingItems ||
                            !areaId
                        }
                    />

                    <FormSelect
                        label="Damage Note"
                        placeholder="Select damage note"
                        options={damageNotes.map((item) => ({
                            value: String(item.id),
                            label: item.name,
                        }))}
                        value={damageNoteId}
                        onValueChange={(value) =>
                            setDamageNoteId(value ?? "")
                        }
                        disabled={saving || loadingOptions}
                    />

                    <FormTextarea
                        label="Note"
                        placeholder="Enter damage note"
                        value={note}
                        onChange={(event) => setNote(event.target.value)}
                        rows={3}
                        disabled={saving}
                    />

                    {isEdit && (
                        <FormSelect
                            label="Status"
                            value={isActive ? "true" : "false"}
                            onValueChange={(value) =>
                                setIsActive(value === "true")
                            }
                            options={[
                                {
                                    value: "true",
                                    label: "Active",
                                },
                                {
                                    value: "false",
                                    label: "Repaired",
                                },
                            ]}
                            disabled={saving}
                        />
                    )}

                    <div className="space-y-2">
                        <label className="text-sm font-medium">
                            {!isEdit && (
                                <span className="ml-1 text-destructive">
                                    *
                                </span>
                            )}
                        </label>

                        {loadingPhoto && (
                            <div className="flex min-h-40 items-center justify-center gap-2 rounded-lg border text-sm text-muted-foreground">
                                <Loader2 className="h-4 w-4 animate-spin" />
                                Loading damage photo...
                            </div>
                        )}

                        {!loadingPhoto && previewUrl ? (
                            <div className="space-y-3">
                                <div className="flex min-h-56 items-center justify-center overflow-hidden rounded-lg border bg-muted p-2">
                                    <img
                                        src={previewUrl}
                                        alt="Damage preview"
                                        className="max-h-72 max-w-full object-contain"
                                        style={{
                                            transform: `rotate(${rotation}deg)`,
                                        }}
                                    />
                                </div>

                                <div className="flex flex-wrap gap-2">
                                    <Button
                                        type="button"
                                        size="icon"
                                        variant="outline"
                                        title="Rotate left"
                                        disabled={saving}
                                        onClick={() =>
                                            handleRotate("left")
                                        }
                                    >
                                        <RotateCcw className="h-4 w-4" />
                                    </Button>

                                    <Button
                                        type="button"
                                        size="icon"
                                        variant="outline"
                                        title="Rotate right"
                                        disabled={saving}
                                        onClick={() =>
                                            handleRotate("right")
                                        }
                                    >
                                        <RotateCw className="h-4 w-4" />
                                    </Button>

                                    <Button
                                        type="button"
                                        variant="outline"
                                        disabled={saving}
                                        onClick={() =>
                                            fileInputRef.current?.click()
                                        }
                                    >
                                        <ImagePlus className="mr-2 h-4 w-4" />
                                        Replace Photo
                                    </Button>
                                </div>
                            </div>
                        ) : !loadingPhoto ? (
                            <Button
                                type="button"
                                variant="outline"
                                className="w-full"
                                disabled={saving}
                                onClick={() =>
                                    fileInputRef.current?.click()
                                }
                            >
                                <ImagePlus className="mr-2 h-4 w-4" />
                                Select Photo
                            </Button>
                        ) : null}

                        <input
                            ref={fileInputRef}
                            type="file"
                            accept="image/*"
                            className="hidden"
                            onChange={handleReplace}
                        />

                        {selectedFile && (
                            <p className="text-xs text-muted-foreground">
                                {selectedFile.name} (
                                {(selectedFile.size / 1024).toFixed(1)} KB)
                            </p>
                        )}
                    </div>

                    {error && (
                        <p className="text-sm text-destructive">
                            {error}
                        </p>
                    )}
                </div>

                <DialogFooter>
                    <Button
                        type="button"
                        variant="outline"
                        disabled={saving}
                        onClick={handleClose}
                    >
                        Cancel
                    </Button>

                    <Button
                        type="button"
                        disabled={
                            saving ||
                            loadingOptions ||
                            loadingItems ||
                            loadingPhoto
                        }
                        onClick={handleSubmit}
                    >
                        {saving && (
                            <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                        )}
                        {isEdit ? "Save Changes" : "Add Damage"}
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    );
}
