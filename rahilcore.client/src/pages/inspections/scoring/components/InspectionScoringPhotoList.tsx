import { useEffect, useRef, useState } from "react";
import { ImageIcon, RefreshCw } from "lucide-react";

import type { InspectionScoringItem } from "../../../../types/inspection";
import type { FileAccess } from "../../../../types/file";

import { inspectionService } from "../../../../services/inspection-service";
import InspectionScoringPhotoDialog from "../dialogs/InspectionScoringPhotoDialog";

interface InspectionScoringPhotoListProps {
    inspectionId: number;
    item: InspectionScoringItem;
    editRequested: boolean;
    onEditRequestHandled: () => void;
    onEditPhoto: (
        photo: FileAccess,
        itemId: number,
        resultId: number,
        itemName: string
    ) => void;
}

const MAX_VISIBLE_PHOTOS = 5;

export default function InspectionScoringPhotoList({
    inspectionId,
    item,
    editRequested,
    onEditRequestHandled,
    onEditPhoto,
}: InspectionScoringPhotoListProps) {
    const containerRef = useRef<HTMLDivElement>(null);

    const [photos, setPhotos] = useState<FileAccess[]>([]);
    const [loading, setLoading] = useState(false);
    const [error, setError] = useState(false);
    const [loaded, setLoaded] = useState(false);
    const [retryKey, setRetryKey] = useState(0);

    const resultId = item.resultId;

    const [selectedPhoto, setSelectedPhoto] = useState<FileAccess | null>(null);

    // Lazy load photos when the item approaches the viewport.
    useEffect(() => {
        const element = containerRef.current;

        if (
            !element ||
            resultId == null ||
            item.inputType !== "PHOTO" ||
            loaded
        ) {
            return;
        }

        let cancelled = false;

        const fetchPhotos = async () => {
            try {
                setLoading(true);
                setError(false);

                const response =
                    await inspectionService.getScoringPhotos(
                        inspectionId,
                        resultId
                    );

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message || "Failed to load photos."
                    );
                }

                if (cancelled) return;

                setPhotos(response.data);
                setLoaded(true);
            } catch (err) {
                if (cancelled) return;

                console.error(
                    "Failed to fetch scoring photos:",
                    err
                );

                setError(true);
            } finally {
                if (!cancelled) {
                    setLoading(false);
                }
            }
        };

        const observer = new IntersectionObserver(
            (entries) => {
                if (!entries[0]?.isIntersecting) return;

                observer.disconnect();
                void fetchPhotos();
            },
            {
                rootMargin: "150px",
            }
        );

        observer.observe(element);

        return () => {
            cancelled = true;
            observer.disconnect();
        };
    }, [
        inspectionId,
        resultId,
        item.inputType,
        loaded,
        retryKey,
    ]);

    useEffect(() => {
        if (!editRequested || !loaded) return;

        const photo = photos[0];

        if (photo && resultId != null) {
            onEditPhoto(
                photo,
                item.id,
                resultId,
                item.name
            );
        }

        onEditRequestHandled();
    }, [
        editRequested,
        loaded,
        photos,
        resultId,
        item.id,
        item.name,
        onEditPhoto,
        onEditRequestHandled,
    ]);

    const handleRetry = () => {
        setError(false);
        setLoaded(false);
        setRetryKey((prev) => prev + 1);
    };

    const visiblePhotos = photos.slice(0, MAX_VISIBLE_PHOTOS);

    const remainingPhotos = Math.max(
        0,
        photos.length - MAX_VISIBLE_PHOTOS
    );

    if (item.inputType !== "PHOTO") return null;

    return (
        <>
            <div
                ref={containerRef}
                className="space-y-2"
            >
                {loading && (
                    <div className="flex items-center gap-2 text-xs text-muted-foreground">
                        <RefreshCw className="h-3.5 w-3.5 animate-spin" />
                        Loading photos...
                    </div>
                )}

                {error && (
                    <button
                        type="button"
                        onClick={handleRetry}
                        className="text-xs text-destructive hover:underline"
                    >
                        Failed to load photos. Try again.
                    </button>
                )}

                {!resultId && (
                    <p className="text-xs text-muted-foreground">
                        No photos added yet.
                    </p>
                )}

                {!loading &&
                    !error &&
                    loaded &&
                    photos.length === 0 && (
                        <div className="flex items-center gap-2 text-xs text-muted-foreground">
                            <ImageIcon className="h-3.5 w-3.5" />
                            No photos available.
                        </div>
                    )}

                {visiblePhotos.length > 0 && (
                    <div className="flex flex-wrap items-center gap-2">
                        {visiblePhotos.map((photo, index) => {
                            const isLastVisible =
                                index === MAX_VISIBLE_PHOTOS - 1 &&
                                remainingPhotos > 0;

                            return (
                                <button
                                    key={`${photo.fileName}-${index}`}
                                    type="button"
                                    onClick={() => setSelectedPhoto(photo)}
                                    title={`View ${photo.fileName}`}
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
                                        <div
                                            className="
                                                absolute inset-0
                                                flex items-center justify-center
                                                bg-black/60
                                                text-sm font-semibold
                                                text-white
                                            "
                                        >
                                            +{remainingPhotos}
                                        </div>
                                    )}
                                </button>
                            );
                        })}
                    </div>
                )}
            </div>

            {/* Single Photo Preview */}
            <InspectionScoringPhotoDialog
                key={selectedPhoto?.url ?? "closed"}
                open={!!selectedPhoto}
                photo={selectedPhoto}
                itemName={item.name}
                onOpenChange={(open) => {
                    if (!open) {
                        setSelectedPhoto(null);
                    }
                }}
            />
        </>
    );
}