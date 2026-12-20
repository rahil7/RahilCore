
import { useState } from "react";
import {
    RefreshCw,
    ZoomIn,
    ZoomOut,
    RotateCcw,
    RotateCw,
    X
} from "lucide-react";

import {
    Dialog,
    DialogContent,
    DialogTitle,
} from "../../../../components/ui/dialog";

import { Button } from "../../../../components/ui/button";
import type { FileAccess } from "../../../../types/file";

interface InspectionScoringPhotoDialogProps {
    open: boolean;
    photo: FileAccess | null;
    itemName: string;
    onOpenChange: (open: boolean) => void;
}

function formatFileSize(size: number) {
    if (size < 1024) return `${size} B`;

    if (size < 1024 * 1024) {
        return `${(size / 1024).toFixed(1)} KB`;
    }

    return `${(size / (1024 * 1024)).toFixed(1)} MB`;
}

export default function InspectionScoringPhotoDialog({
    open,
    photo,
    itemName,
    onOpenChange
}: InspectionScoringPhotoDialogProps) {
    const [zoom, setZoom] = useState(1);
    const [rotation, setRotation] = useState(0);

    const [imageLoaded, setImageLoaded] = useState(false);
    const [imageError, setImageError] = useState(false);

    const handleZoomIn = () => {
        setZoom((prev) => Math.min(4, prev + 0.25));
    };

    const handleZoomOut = () => {
        setZoom((prev) => Math.max(1, prev - 0.25));
    };

    const handleRotateLeft = () => {
        setRotation((prev) => (prev - 90 + 360) % 360);
    };

    const handleRotateRight = () => {
        setRotation((prev) => (prev + 90) % 360);
    };

    const handleReset = () => {
        setZoom(1);
        setRotation(0);
    };

    const handleOpenChange = (value: boolean) => {
        if (!value) {
            setZoom(1);
            setRotation(0);
            setImageLoaded(false);
            setImageError(false);
        }

        onOpenChange(value);
    };

    return (
        <Dialog
            open={open && !!photo}
            onOpenChange={handleOpenChange}
        >
            <DialogContent
                showCloseButton={false}
                className="
                    !flex !flex-col !gap-3
                    !w-[92vw] !max-w-[1500px]
                    !h-[88vh] !max-h-[88vh]
                    overflow-hidden
                    p-4 sm:p-5
                "
            >
                {photo && (
                    <>
                        {/* Header */}
                        <div className="flex shrink-0 items-start justify-between gap-4">
                            <div className="min-w-0 flex-1">
                                <DialogTitle className="truncate text-sm font-medium">
                                    {itemName}
                                </DialogTitle>

                                <p className="truncate text-xs text-muted-foreground">
                                    {photo.fileName} · {formatFileSize(photo.fileSize)}
                                </p>
                            </div>

                            <div className="flex shrink-0 items-center gap-2">
                                <Button
                                    type="button"
                                    variant="outline"
                                    size="icon"
                                    onClick={handleZoomOut}
                                    disabled={zoom <= 1}
                                    title="Zoom out"
                                >
                                    <ZoomOut className="h-4 w-4" />
                                </Button>

                                <span className="w-12 text-center text-xs tabular-nums">
                                    {Math.round(zoom * 100)}%
                                </span>

                                <Button
                                    type="button"
                                    variant="outline"
                                    size="icon"
                                    onClick={handleZoomIn}
                                    disabled={zoom >= 4}
                                    title="Zoom in"
                                >
                                    <ZoomIn className="h-4 w-4" />
                                </Button>

                                <div className="mx-1 h-6 border-l" />

                                <Button
                                    type="button"
                                    variant="outline"
                                    size="icon"
                                    onClick={handleRotateLeft}
                                    title="Rotate left"
                                >
                                    <RotateCcw className="h-4 w-4" />
                                </Button>

                                <Button
                                    type="button"
                                    variant="outline"
                                    size="icon"
                                    onClick={handleRotateRight}
                                    title="Rotate right"
                                >
                                    <RotateCw className="h-4 w-4" />
                                </Button>

                                <Button
                                    type="button"
                                    variant="outline"
                                    size="icon"
                                    onClick={handleReset}
                                    title="Reset view"
                                >
                                    <RefreshCw className="h-4 w-4" />
                                </Button>

                                <Button
                                    type="button"
                                    variant="ghost"
                                    size="icon"
                                    onClick={() => handleOpenChange(false)}
                                    title="Close"
                                >
                                    <X className="h-4 w-4" />
                                </Button>
                            </div>
                        </div>

                        {/* Image Viewer */}
                        <div
                            className="
                                relative min-h-0 flex-1
                                overflow-auto
                                rounded-lg
                                bg-black
                                overscroll-contain
                            "
                        >
                            {imageError ? (
                                <div className="flex h-full items-center justify-center p-4 text-sm text-white">
                                    Failed to load image.
                                    Please try again.
                                </div>
                            ) : (
                                <>
                                    {!imageLoaded && (
                                        <div className="absolute inset-0 z-10 flex items-center justify-center text-sm text-white">
                                            <RefreshCw className="mr-2 h-4 w-4 animate-spin" />
                                            Loading image...
                                        </div>
                                    )}

                                    {imageLoaded && (
                                        <div
                                            className="flex min-h-full min-w-full items-center justify-center"
                                            style={{
                                                width: `${zoom * 100}%`,
                                                height: `${zoom * 100}%`,
                                                minHeight: "100%",
                                                minWidth: "100%",
                                            }}
                                        >
                                            <img
                                                src={photo.url}
                                                alt={photo.fileName}
                                                draggable={false}
                                                style={{
                                                    maxWidth: `${100 / zoom}%`,
                                                    maxHeight: `${100 / zoom}%`,
                                                    objectFit: "contain",
                                                    transform: `rotate(${rotation}deg) scale(${zoom})`,
                                                    transformOrigin: "center center",
                                                    transition:
                                                        "transform 150ms ease",
                                                }}
                                                className="select-none"
                                            />
                                        </div>
                                    )}

                                    {/* Image loader */}
                                    {!imageLoaded && (
                                        <img
                                            src={photo.url}
                                            alt=""
                                            className="hidden"
                                            onLoad={() => {
                                                setImageLoaded(true);
                                                setImageError(false);
                                            }}
                                            onError={() => {
                                                setImageError(true);
                                            }}
                                        />
                                    )}
                                </>
                            )}
                        </div>

                        {/* Footer */}
                        <p className="shrink-0 text-center text-xs text-muted-foreground">
                            Zoom to inspect details · Rotate to adjust
                            image orientation
                        </p>
                    </>
                )}
            </DialogContent>
        </Dialog>
    );
}
