import { useMemo, useState } from "react";
import { ChevronDown, ChevronUp, ImageIcon, Pencil } from "lucide-react";
import type { InspectionScoringItem, InspectionScoringResponse } from "../../../../types/inspection";
import { Button } from "../../../../components/ui/button";
import type { InspectionScoringItemUpdateRequest } from "../dialogs/InspectionScoringItemDialog";
import InspectionScoringItemDialog from "../dialogs/InspectionScoringItemDialog";

interface InspectionPointsTabProps {
    group: InspectionScoringResponse["inspectionGroup"][number];
}

export default function InspectionPointsTab({
    group,
}: InspectionPointsTabProps) {
    const [expandedSections, setExpandedSections] = useState<Set<number>>(
        new Set()
    );

    // Calculate group progress
    const progress = useMemo(() => {
        const items = group.sections.flatMap((section) =>
            section.subsections.flatMap((subsection) => subsection.items)
        );

        const completed = items.filter(
            (item) =>
                item.value !== null &&
                item.value !== undefined &&
                item.value !== ""
        ).length;

        return {
            total: items.length,
            completed,
            percentage:
                items.length > 0
                    ? Math.round((completed / items.length) * 100)
                    : 0,
        };
    }, [group]);

    // Calculate progress for each section
    const getSectionProgress = (section: (typeof group.sections)[number]) => {
        const items = section.subsections.flatMap(
            (subsection) => subsection.items
        );

        const completed = items.filter(
            (item) =>
                item.value !== null &&
                item.value !== undefined &&
                item.value !== ""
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

    const [editingItem, setEditingItem] =
        useState<InspectionScoringItem | null>(null);

    const [editedItems, setEditedItems] = useState<Record<number, InspectionScoringItemUpdateRequest>>({});


    return (
        <div className="space-y-4">
            {/* Group Progress & Controls */}
            <div className="space-y-3">
                <div className="flex flex-wrap items-center justify-between gap-3">
                    <div className="text-sm font-medium">
                        Inspection Progress
                        <span className="ml-2 text-muted-foreground">
                            {progress.completed} / {progress.total} completed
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

                {/* Overall Progress Bar */}
                <div className="h-2 overflow-hidden rounded-full bg-muted">
                    <div
                        className="h-full rounded-full bg-primary transition-all"
                        style={{ width: `${progress.percentage}%` }}
                    />
                </div>

                <div className="text-xs text-muted-foreground">
                    {progress.percentage}% completed
                </div>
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
                                <div className="min-w-0 flex-1 space-y-1">
                                    <p className="font-semibold">
                                        {section.name}
                                    </p>

                                    <p className="text-xs text-muted-foreground">
                                        {sectionProgress.completed} /{" "}
                                        {sectionProgress.total} items completed
                                    </p>
                                </div>

                                <div className="flex shrink-0 items-center gap-3">
                                    {/* Section Progress */}
                                    <div className="hidden w-20 sm:block">
                                        <div className="h-1.5 overflow-hidden rounded-full bg-muted">
                                            <div
                                                className="h-full rounded-full bg-primary transition-all"
                                                style={{
                                                    width: `${sectionProgress.total > 0
                                                        ? (sectionProgress.completed /
                                                            sectionProgress.total) *
                                                        100
                                                        : 0
                                                        }%`,
                                                }}
                                            />
                                        </div>
                                    </div>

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
                                            (item) => item.value != null && item.value !== ""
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
                                                        {subsectionCompleted} / {subsectionTotal} items completed
                                                    </span>
                                                </div>

                                                {/* Inspection Items */}
                                                <div className="divide-y">
                                                    {subsection.items.map((item) => {
                                                        const saved = editedItems[item.id];

                                                        const currentValue = saved?.value ?? item.value ?? "";
                                                        const resultLabel =
                                                            item.options?.find((option) => option.value === currentValue)?.label ??
                                                            (currentValue || "Not scored");

                                                        const isScored = currentValue !== "";
                                                        const photoCount = (item.photos?.length ?? 0) + (saved?.photos.length ?? 0);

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
                                                                            className={`inline-flex items-center rounded-full border px-2 py-0.5 text-xs font-medium ${isScored
                                                                                    ? "border-green-200 bg-green-50 text-green-700"
                                                                                    : "border-muted bg-muted text-muted-foreground"
                                                                                }`}
                                                                        >
                                                                            {resultLabel}
                                                                        </span>
                                                                    </div>

                                                                    {item.description && (
                                                                        <p className="break-words text-sm text-muted-foreground">
                                                                            {item.description}
                                                                        </p>
                                                                    )}

                                                                    {item.havePhoto && (
                                                                        <div
                                                                            className={`flex items-center gap-1.5 text-xs ${item.isRequiredPhoto && photoCount === 0
                                                                                    ? "text-amber-600"
                                                                                    : "text-muted-foreground"
                                                                                }`}
                                                                        >
                                                                            <ImageIcon className="h-3.5 w-3.5" />

                                                                            {photoCount > 0 ? (
                                                                                <span>
                                                                                    {photoCount}{" "}
                                                                                    {photoCount === 1 ? "photo" : "photos"}
                                                                                </span>
                                                                            ) : item.isRequiredPhoto ? (
                                                                                <span>
                                                                                    Photo required · No photos added
                                                                                </span>
                                                                            ) : (
                                                                                <span>
                                                                                    No photos added (optional)
                                                                                </span>
                                                                            )}
                                                                        </div>
                                                                    )}
                                                                </div>

                                                                <Button
                                                                    type="button"
                                                                    variant="outline"
                                                                    size="sm"
                                                                    onClick={() => setEditingItem(item)}
                                                                >
                                                                    <Pencil className="h-3.5 w-3.5" />
                                                                    Edit
                                                                </Button>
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

            <InspectionScoringItemDialog
                key={editingItem?.id ?? "empty"}
                open={!!editingItem}
                onOpenChange={(open) => {
                    if (!open) setEditingItem(null);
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