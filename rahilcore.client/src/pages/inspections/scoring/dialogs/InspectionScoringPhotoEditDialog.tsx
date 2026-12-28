import { toast } from "sonner";
import { useEffect, useRef, useState } from "react";
import {
    ImagePlus,
    Loader2,
    RotateCcw,
    RotateCw,
} from "lucide-react";

import type { FileAccess } from "../../../../types/file";

import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "../../../../components/ui/dialog";

import { Button } from "../../../../components/ui/button";
import { FormTextarea } from "../../../../components/common/FormTextarea";

interface InspectionScoringPhotoEditDialogProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    photo: FileAccess | null;
    itemName: string;
    onSave: (file: File, note: string) => Promise<void>;
}

export default function InspectionScoringPhotoEditDialog({
    open,
    onOpenChange,
    photo,
    itemName,
    onSave
}: InspectionScoringPhotoEditDialogProps) {
    return (
        <PhotoEditForm
            key={`${photo?.url ?? "new"}-${open}`}
            open={open}
            onOpenChange={onOpenChange}
            photo={photo}
            itemName={itemName}
            onSave={onSave}
        />
    );
}

interface PhotoEditFormProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    photo: FileAccess | null;
    itemName: string;
    onSave: (file: File, note: string) => Promise<void>;
}

function PhotoEditForm({
    open,
    onOpenChange,
    photo,
    itemName,
    onSave,
}: PhotoEditFormProps) {
    const fileInputRef = useRef<HTMLInputElement>(null);
    const blobUrlRef = useRef<string | null>(null);

    const [previewUrl, setPreviewUrl] = useState(photo?.url ?? "");
    const [rotation, setRotation] = useState(0);
    const [selectedFile, setSelectedFile] = useState<File | null>(null);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [note, setNote] = useState("");

    useEffect(() => {
        return () => {
            if (blobUrlRef.current) {
                URL.revokeObjectURL(blobUrlRef.current);
            }
        };
    }, []);

    const handleRotate = (direction: "left" | "right") => {
        setRotation((prev) =>
            direction === "left"
                ? prev - 90
                : prev + 90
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

        if (blobUrlRef.current) {
            URL.revokeObjectURL(blobUrlRef.current);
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

            // Required when loading an image from another origin.
            image.crossOrigin = "anonymous";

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
            (/\.(png)$/i.test(photo?.fileName ?? "")
                ? "image/png"
                : /\.(webp)$/i.test(photo?.fileName ?? "")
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
            selectedFile?.name ?? photo?.fileName ?? "";

        const fileName = originalName.replace(
            /\.[^.]+$/,
            ""
        );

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

    const handleSave = async () => {
        if (saving || !previewUrl) return;

        if (!photo && !selectedFile) return;

        try {
            setSaving(true);
            setError(null);

            const file = await createRotatedFile();

            await onSave(file, note.trim());

            toast.success(
                photo
                    ? `${itemName} photo berhasil diupdate`
                    : `${itemName} photo berhasil ditambahkan`
            );

            onOpenChange(false);
        } catch (err) {
            setError(
                err instanceof Error
                    ? err.message
                    : "Failed to save photo."
            );
        } finally {
            setSaving(false);
        }
    };

    const hasChanges =
        photo !== null
            ? (
                selectedFile !== null ||
                rotation % 360 !== 0 ||
                note.trim().length > 0
            )
            : selectedFile !== null;

    const handleClose = () => {
        if (saving) return;

        onOpenChange(false);
    };

    return (
        <Dialog
            open={open}
            onOpenChange={(nextOpen) => {
                if (!nextOpen) handleClose();
            }}
        >
            <DialogContent
                className="
                    flex
                    w-[calc(100vw-2rem)]
                    !max-w-[1400px]
                    h-[90vh]
                    max-h-[900px]
                    flex-col
                    overflow-hidden
                "
            >
                <DialogHeader>
                    <DialogTitle>{itemName}</DialogTitle>

                    <DialogDescription>
                        Rotate or replace the inspection photo.
                    </DialogDescription>
                </DialogHeader>

                {/* Toolbar */}
                <div className="flex flex-wrap items-center justify-between gap-3">
                    <div className="min-w-0">
                        <p className="truncate text-sm font-medium">
                            {selectedFile?.name ?? photo?.fileName ?? ""}
                        </p>

                        <p className="text-xs text-muted-foreground">
                            {selectedFile
                                ? `${(selectedFile.size / 1024).toFixed(1)} KB`
                                : "Current photo"}
                        </p>
                    </div>

                    <div className="flex flex-wrap items-center gap-2">
                        <Button
                            type="button"
                            size="icon"
                            variant="outline"
                            title="Rotate left"
                            disabled={saving || !previewUrl}
                            onClick={() => handleRotate("left")}
                        >
                            <RotateCcw className="h-4 w-4" />
                        </Button>

                        <Button
                            type="button"
                            size="icon"
                            variant="outline"
                            title="Rotate right"
                            disabled={saving || !previewUrl}
                            onClick={() => handleRotate("right")}
                        >
                            <RotateCw className="h-4 w-4" />
                        </Button>

                        <Button
                            type="button"
                            variant="outline"
                            disabled={saving}
                            onClick={() => fileInputRef.current?.click()}
                        >
                            <ImagePlus className="mr-2 h-4 w-4" />
                            {photo || selectedFile ? "Replace Photo" : "Add Photo"}
                        </Button>

                        <input
                            ref={fileInputRef}
                            type="file"
                            accept="image/*"
                            className="hidden"
                            onChange={handleReplace}
                        />
                    </div>
                </div>

                {/* Image Preview */}
                <div className="
                    flex
                    min-h-0
                    flex-1
                    w-full
                    items-center
                    justify-center
                    overflow-hidden
                    rounded-lg
                    border
                    bg-muted/30
                ">
                    {previewUrl ? (
                        <img
                            src={previewUrl}
                            alt={photo?.fileName ?? selectedFile?.name ?? "Inspection photo"}
                            className="max-h-full max-w-full object-contain"
                            style={{ transform: `rotate(${rotation}deg)` }}
                        />
                    ) : (
                        <div className="flex flex-col items-center justify-center gap-3 p-6 text-center">
                            <ImagePlus className="h-12 w-12 text-muted-foreground" />

                            <div>
                                <p className="font-medium">
                                    No photo available
                                </p>
                                <p className="text-sm text-muted-foreground">
                                    Click Add Photo to upload an inspection photo.
                                </p>
                            </div>

                            <Button
                                type="button"
                                variant="outline"
                                disabled={saving}
                                onClick={() => fileInputRef.current?.click()}
                            >
                                <ImagePlus className="mr-2 h-4 w-4" />
                                Add Photo
                            </Button>
                        </div>
                    )}
                </div>

                <FormTextarea
                    label="Catatan"
                    placeholder="Tambahkan catatan"
                    value={note}
                    onChange={(event) => setNote(event.target.value)}
                    rows={3}
                    disabled={saving}
                />

                <p className="text-center text-xs text-muted-foreground">
                    Rotate to adjust image orientation or replace with another photo.
                </p>

                {error && (
                    <div className="rounded-md border border-destructive/30 bg-destructive/5 px-3 py-2">
                        <p className="text-sm text-destructive">
                            {error}
                        </p>
                    </div>
                )}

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
                        disabled={!hasChanges || saving}
                        onClick={handleSave}
                    >
                        {saving ? (
                            <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                        ) : null}

                        {saving ? "Saving..." : "Save Changes"}
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    );
}
