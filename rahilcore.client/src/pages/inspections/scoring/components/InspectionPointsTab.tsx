
import { useMemo, useState } from "react";
import {
    ChevronDown,
    ChevronUp,
    Pencil,
} from "lucide-react";

import type {
    InspectionScoringItem,
    InspectionScoringGroup,
} from "../../../../types/inspection";

import { Button } from "../../../../components/ui/button";

import {
    inspectionItemBadgeConfig,
    inspectionItemTypeBadgeConfig,
} from "../../../../config/status-config";

import type { InspectionScoringItemUpdateRequest } from "../dialogs/InspectionScoringItemDialog";
import InspectionScoringItemDialog from "../dialogs/InspectionScoringItemDialog";
import InspectionScoringPhotoList from "./InspectionScoringPhotoList";

interface InspectionPointsTabProps {
    inspectionId: number;
    group: InspectionScoringGroup;
    readOnly: boolean;
}

export default function InspectionPointsTab({
    inspectionId,
    group,
    readOnly
}: InspectionPointsTabProps) {
    const [expandedSections, setExpandedSections] = useState<Set<number>>(
        new Set()
    );

    const [editingItem, setEditingItem] =
        useState<InspectionScoringItem | null>(null);

    const [editedItems, setEditedItems] = useState<
        Record<number, InspectionScoringItemUpdateRequest>
    >({});

    // Get current photo count, including locally added photos
    const getPhotoCount = (item: InspectionScoringItem) => {
        const saved = editedItems[item.id];

        return (
            (item.photos?.length ?? 0) +
            (saved?.photos.length ?? 0)
        );
    };

    // Check whether an inspection item is completed
    const isItemCompleted = (item: InspectionScoringItem) => {
        if (item.inputType === "PHOTO") {
            if (!item.isRequiredPhoto) return true;

            return getPhotoCount(item) > 0;
        }

        const saved = editedItems[item.id];
        const currentValue = saved
            ? saved.value
            : item.value ?? "";

        return currentValue !== "";
    };

    // Calculate group progress
    const progress = useMemo(() => {
        const items = group.sections.flatMap((section) =>
            section.subsections.flatMap(
                (subsection) => subsection.items
            )
        );

        const completed = items.filter(isItemCompleted).length;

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

        const completed = items.filter(isItemCompleted).length;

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
                                        const subsectionTotal =
                                            subsection.items.length;

                                        const subsectionCompleted =
                                            subsection.items.filter(
                                                isItemCompleted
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

                                                    <span className="text-xs text-muted-foreground">
                                                        {subsectionCompleted} /{" "}
                                                        {subsectionTotal}
                                                    </span>
                                                </div>

                                                {/* Inspection Items */}
                                                <div className="divide-y">
                                                    {subsection.items.map((item) => {
                                                        const saved =
                                                            editedItems[item.id];

                                                        const currentValue = saved
                                                            ? saved.value
                                                            : item.value ?? "";

                                                        const currentNote = saved
                                                            ? saved.note ?? ""
                                                            : item.note ?? "";

                                                        const resultLabel =
                                                            item.options?.find(
                                                                (option) =>
                                                                    option.value ===
                                                                    currentValue
                                                            )?.label ??
                                                            (currentValue ||
                                                                "Not scored");

                                                        const isPhotoItem =
                                                            item.inputType === "PHOTO";

                                                        const badgeClass = isPhotoItem
                                                            ? inspectionItemTypeBadgeConfig.PHOTO
                                                            : inspectionItemBadgeConfig[
                                                            currentValue
                                                            ] ??
                                                            "border-muted bg-muted text-muted-foreground";

                                                        return (
                                                            <div
                                                                key={item.id}
                                                                className="flex items-start justify-between gap-4 p-4 transition-colors hover:bg-muted/20"
                                                            >
                                                                <div className="min-w-0 flex-1 space-y-2">
                                                                    {/* Item Name & Result */}
                                                                    <div className="flex flex-wrap items-center gap-2">
                                                                        <p className="text-sm font-medium">
                                                                            {item.name}
                                                                        </p>

                                                                        <span
                                                                            className={`inline-flex items-center rounded-full border px-2 py-0.5 text-xs font-medium ${badgeClass}`}
                                                                        >
                                                                            {isPhotoItem
                                                                                ? "PHOTO"
                                                                                : resultLabel}
                                                                        </span>
                                                                    </div>

                                                                    {/* Description */}
                                                                    {item.description && (
                                                                        <p className="break-words text-sm text-muted-foreground">
                                                                            {item.description}
                                                                        </p>
                                                                    )}

                                                                    {/* Note */}
                                                                    {currentNote && (
                                                                        <p
                                                                            className="truncate text-xs text-muted-foreground"
                                                                            title={currentNote}
                                                                        >
                                                                            {currentNote}
                                                                        </p>
                                                                    )}

                                                                    {/* Photo List */}
                                                                    {isPhotoItem && (
                                                                        <InspectionScoringPhotoList
                                                                            inspectionId={inspectionId}
                                                                            item={item}
                                                                        />
                                                                    )}
                                                                </div>

                                                                {/* Edit Button */}
                                                                {!readOnly && (
                                                                    <Button
                                                                        type="button"
                                                                        variant="outline"
                                                                        size="sm"
                                                                        onClick={() => setEditingItem(item)}
                                                                    >
                                                                        <Pencil className="h-3.5 w-3.5" />
                                                                        Edit
                                                                    </Button>
                                                                )}
                                                            </div>
                                                        );
                                                    })}
                                                </div>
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
                key={editingItem?.id ?? "empty"}
                open={!!editingItem}
                onOpenChange={(open) => {
                    if (!open) {
                        setEditingItem(null);
                    }
                }}
                item={editingItem}
                onSubmit={async (itemId, request) => {
                    setEditedItems((prev) => ({
                        ...prev,
                        [itemId]: request,
                    }));

                    setEditingItem(null);
                }}
            />
        </div>
    );
}
