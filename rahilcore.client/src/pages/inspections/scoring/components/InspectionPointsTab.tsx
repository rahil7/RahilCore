
import { useCallback, useEffect, useMemo, useState } from "react";
import {
    ChevronDown,
    ChevronUp,
    Pencil,
} from "lucide-react";

import type {
    InspectionScoringItem,
    InspectionScoringGroup,
    InspectionScoringSubsection,
} from "../../../../types/inspection";

import { Button } from "../../../../components/ui/button";

import {
    inspectionItemBadgeConfig,
    inspectionItemTypeBadgeConfig,
} from "../../../../config/status-config";

import InspectionScoringItemDialog, { type InspectionItemUpdateRequest } from "../dialogs/InspectionScoringItemDialog";
import InspectionScoringPhotoList from "./InspectionScoringPhotoList";
import { inspectionService } from "../../../../services/inspection-service";
import type { FileAccess } from "../../../../types/file";
import InspectionScoringTireDialog from "../dialogs/InspectionScoringTireDialog";
import InspectionScoringPhotoEditDialog from "../dialogs/InspectionScoringPhotoEditDialog";

interface InspectionPointsTabProps {
    inspectionId: number;
    group: InspectionScoringGroup;
    readOnly: boolean;
}

function isItemCompleted(
    item: InspectionScoringItem,
    editedItems: Record<number, InspectionItemUpdateRequest>
): boolean {
    if (item.inputType === "PHOTO") {
        return !item.isRequiredPhoto || (item.photos?.length ?? 0) > 0;
    }

    const saved = item.resultId
        ? editedItems[item.resultId]
        : undefined;

    const currentValue = saved
        ? saved.value
        : item.value ?? "";

    return currentValue.trim() !== "";
}

export default function InspectionPointsTab({
    inspectionId,
    group,
    readOnly
}: InspectionPointsTabProps) {
    const [expandedSections, setExpandedSections] = useState<Set<number>>(new Set());

    const [editingItem, setEditingItem] =useState<InspectionScoringItem | null>(null);

    const [editedItems, setEditedItems] = useState<Record<number, InspectionItemUpdateRequest>>({});

    const [editingTire, setEditingTire] = useState<InspectionScoringSubsection | null>(null);

    const [editingPhoto, setEditingPhoto] = useState<{
        photo: FileAccess | null;
        itemId: number;
        resultId: number;
        itemName: string;
    } | null>(null);

    const [editPhotoRequestId, setEditPhotoRequestId] = useState<number | null>(null);

    // Calculate group progress
    const progress = useMemo(() => {
        const items = group.sections.flatMap((section) =>
            section.subsections.flatMap(
                (subsection) => subsection.items
            )
        );

        const completed = items.filter((item) =>
            isItemCompleted(item, editedItems)
        ).length;

        return {
            total: items.length,
            completed,
        };
    }, [group, editedItems]);

    // Calculate progress for each section
    const getSectionProgress = (
        section: (typeof group.sections)[number]
    ) => {
        const items = section.subsections.flatMap(
            (subsection) => subsection.items
        );

        const completed = items.filter((item) =>
            isItemCompleted(item, editedItems)
        ).length;

        return {
            total: items.length,
            completed,
        };
    };

    const allExpanded =
        group.sections.length > 0 &&
        expandedSections.size === group.sections.length;

    const toggleSection = (sectionId: number) => {
        setExpandedSections((prev) => {
            const next = new Set(prev);

            if (next.has(sectionId)) {
                next.delete(sectionId);
            } else {
                next.add(sectionId);
            }

            return next;
        });
    };

    const toggleAllSections = () => {
        if (allExpanded) {
            setExpandedSections(new Set());
        } else {
            setExpandedSections(
                new Set(group.sections.map((section) => section.id))
            );
        }
    };

    const getItemValue = (item: InspectionScoringItem) => {
        if (item.resultId === null) return item.value ?? "";

        return editedItems[item.resultId]?.value ?? item.value ?? "";
    };

    const getItemNote = (item: InspectionScoringItem) => {
        if (item.inputType === "PHOTO") {
            return editedPhotoNotes[item.id] ?? item.note ?? "";
        }

        if (item.resultId === null) return item.note ?? "";

        return editedItems[item.resultId]?.note ?? item.note ?? "";
    };

    const handleEditPhoto = useCallback(
        async (
            photo: FileAccess | null,
            itemId: number,
            resultId: number,
            itemName: string
        ) => {
            if (!photo) {
                setEditingPhoto({
                    photo: null,
                    itemId,
                    resultId,
                    itemName,
                });
                return;
            }

            const blob = await inspectionService.downloadItemPhoto(
                inspectionId,
                resultId
            );

            const url = URL.createObjectURL(blob);

            setEditingPhoto({
                photo: { ...photo, url },
                itemId,
                resultId,
                itemName,
            });
        },
        [inspectionId]
    );

    useEffect(() => {
        const photoUrl = editingPhoto?.photo?.url;

        return () => {
            if (photoUrl?.startsWith("blob:")) {
                URL.revokeObjectURL(photoUrl);
            }
        };
    }, [editingPhoto]);

    const [photoRefreshKeys, setPhotoRefreshKeys] = useState<Record<number, number>>({});
    const [editedPhotoNotes, setEditedPhotoNotes] = useState<Record<number, string>>({});

    return (
        <div className="space-y-4">
            {/* Group Progress & Controls */}
            <div className="flex flex-wrap items-center justify-between gap-3">
                <div className="text-sm font-medium">
                    Inspection Progress
                    <span className="ml-2 text-muted-foreground">
                        {progress.completed} / {progress.total}
                    </span>
                </div>

                <button
                    type="button"
                    onClick={toggleAllSections}
                    className="text-sm font-medium text-primary hover:underline"
                >
                    {allExpanded ? "Collapse All" : "Expand All"}
                </button>
            </div>

            {/* Sections */}
            <div className="space-y-3">
                {group.sections.map((section) => {
                    const isExpanded = expandedSections.has(section.id);
                    const sectionProgress = getSectionProgress(section);
                    const isTireSection = section.name.toLowerCase() === "ban";

                    return (
                        <div
                            key={section.id}
                            className="overflow-hidden rounded-lg border"
                        >
                            {/* Section Header */}
                            <button
                                type="button"
                                onClick={() => toggleSection(section.id)}
                                aria-expanded={isExpanded}
                                className="flex w-full items-center justify-between gap-4 px-4 py-4 text-left transition-colors hover:bg-muted/40"
                            >
                                <div className="min-w-0 flex-1">
                                    <p className="font-semibold">
                                        {section.name}
                                    </p>
                                </div>

                                <div className="flex shrink-0 items-center gap-3">
                                    <span className="text-xs text-muted-foreground">
                                        {sectionProgress.completed} /{" "}
                                        {sectionProgress.total}
                                    </span>

                                    {isExpanded ? (
                                        <ChevronUp className="h-4 w-4 text-muted-foreground" />
                                    ) : (
                                        <ChevronDown className="h-4 w-4 text-muted-foreground" />
                                    )}
                                </div>
                            </button>

                            {/* Section Content */}
                            {isExpanded && (
                                <div className="space-y-4 border-t bg-muted/10 p-4">
                                    {section.subsections.map((subsection) => {
                                        const subsectionTotal = subsection.items.length;

                                        const subsectionCompleted = subsection.items.filter(
                                            (item) => isItemCompleted(item, editedItems)
                                        ).length;

                                        return (
                                            <div
                                                key={subsection.id}
                                                className="overflow-hidden rounded-md border bg-card"
                                            >
                                                {/* Subsection Header */}
                                                <div className="flex items-center justify-between gap-3 border-b bg-muted/30 px-3 py-3">
                                                    <p className="text-sm font-medium">
                                                        {subsection.name}
                                                    </p>

                                                    <div className="flex items-center gap-3">
                                                        {isTireSection ? (
                                                            !readOnly && (
                                                                <Button
                                                                    type="button"
                                                                    variant="outline"
                                                                    size="sm"
                                                                    onClick={() => setEditingTire(subsection)}
                                                                >
                                                                    <Pencil className="h-3.5 w-3.5" />
                                                                    Edit
                                                                </Button>
                                                            )
                                                        ) : (
                                                            <span className="text-xs text-muted-foreground">
                                                                {subsectionCompleted} / {subsectionTotal}
                                                            </span>
                                                        )}
                                                    </div>
                                                </div>

                                                {/* Inspection Items */}
                                                {!isTireSection && (
                                                    <div className="divide-y">
                                                        {subsection.items.map((item) => {
                                                            const currentValue = getItemValue(item);
                                                            const currentNote = getItemNote(item);

                                                            const resultLabel =
                                                                item.options?.find(
                                                                    (option) => option.value === currentValue
                                                                )?.label ??
                                                                (currentValue || "Not scored");

                                                            const isPhotoItem = item.inputType === "PHOTO";

                                                            const badgeClass = isPhotoItem
                                                                ? inspectionItemTypeBadgeConfig.PHOTO
                                                                : inspectionItemBadgeConfig[currentValue] ??
                                                                "border-muted bg-muted text-muted-foreground";

                                                            return (
                                                                <div
                                                                    key={item.id}
                                                                    className="flex items-start justify-between gap-4 p-4 transition-colors hover:bg-muted/20"
                                                                >
                                                                    <div className="min-w-0 flex-1 space-y-2">
                                                                        <div className="flex flex-wrap items-center gap-2">
                                                                            <p className="text-sm font-medium">
                                                                                {item.name}
                                                                            </p>

                                                                            <span
                                                                                className={`inline-flex items-center rounded-full border px-2 py-0.5 text-xs font-medium ${badgeClass}`}
                                                                            >
                                                                                {isPhotoItem ? "PHOTO" : resultLabel}
                                                                            </span>
                                                                        </div>

                                                                        {item.description && (
                                                                            <p className="break-words text-sm text-muted-foreground">
                                                                                {item.description}
                                                                            </p>
                                                                        )}

                                                                        {currentNote && (
                                                                            <p
                                                                                className="truncate text-xs text-muted-foreground"
                                                                                title={currentNote}
                                                                            >
                                                                                {currentNote}
                                                                            </p>
                                                                        )}

                                                                        {isPhotoItem && (
                                                                            <InspectionScoringPhotoList
                                                                                key={`${item.id}-${photoRefreshKeys[item.id] ?? 0}`}
                                                                                inspectionId={inspectionId}
                                                                                item={item}
                                                                                editRequested={editPhotoRequestId === item.id}
                                                                                onEditRequestHandled={() => setEditPhotoRequestId(null)}
                                                                                onEditPhoto={handleEditPhoto}
                                                                            />
                                                                        )}
                                                                    </div>

                                                                    {!readOnly && (
                                                                        <Button
                                                                            type="button"
                                                                            variant="outline"
                                                                            size="sm"
                                                                            onClick={() => {
                                                                                if (isPhotoItem) {
                                                                                    setEditPhotoRequestId(item.id);
                                                                                    return;
                                                                                }

                                                                                setEditingItem({
                                                                                    ...item,
                                                                                    value: currentValue,
                                                                                    note: currentNote,
                                                                                });
                                                                            }}
                                                                        >
                                                                            <Pencil className="h-3.5 w-3.5" />
                                                                            Edit
                                                                        </Button>
                                                                    )}
                                                                </div>
                                                            );
                                                        })}
                                                    </div>
                                                )}
                                            </div>
                                        );
                                    })}
                                </div>
                            )}
                        </div>
                    );
                })}
            </div>

            {/* Edit Item Dialog */}
            <InspectionScoringItemDialog
                key={`item-${editingItem?.id ?? "empty"}`}
                open={!!editingItem}
                onOpenChange={(open) => {
                    if (!open) {
                        setEditingItem(null);
                    }
                }}
                item={editingItem}
                onSubmit={async (resultId, request) => {
                    const payload: InspectionItemUpdateRequest = {
                        value: request.value,
                        note: request.note,
                    };

                    await inspectionService.updateItem(
                        inspectionId,
                        resultId,
                        payload
                    );

                    setEditedItems((prev) => ({
                        ...prev,
                        [resultId]: payload,
                    }));

                    setEditingItem(null);
                }}
            />

            <InspectionScoringTireDialog
                key={`tire-${editingTire?.id ?? "empty"}`}
                open={!!editingTire}
                onOpenChange={(open) => {
                    if (!open) setEditingTire(null);
                }}
                subsection={editingTire}
                editedItems={editedItems}
                onSubmit={async (updates) => {
                    await inspectionService.tireUpdate(inspectionId, {
                        items: updates,
                    });

                    setEditedItems((prev) => ({
                        ...prev,
                        ...Object.fromEntries(
                            updates.map((update) => [
                                update.resultId,
                                update.request,
                            ])
                        ),
                    }));

                    setEditingTire(null);
                }}
            />

            <InspectionScoringPhotoEditDialog
                open={!!editingPhoto}
                photo={editingPhoto?.photo ?? null}
                itemName={editingPhoto?.itemName ?? ""}
                onOpenChange={(open) => {
                    if (!open) setEditingPhoto(null);
                }}
                onSave={async (file, note) => {
                    if (!editingPhoto) return;

                    await inspectionService.updateItemPhoto(
                        inspectionId,
                        editingPhoto.resultId,
                        { file, note }
                    );

                    setEditedPhotoNotes((prev) => ({
                        ...prev,
                        [editingPhoto.itemId]: note,
                    }));

                    setPhotoRefreshKeys((prev) => ({
                        ...prev,
                        [editingPhoto.itemId]:
                            (prev[editingPhoto.itemId] ?? 0) + 1,
                    }));

                    setEditingPhoto(null);
                }}
            />
        </div>
    );
}
