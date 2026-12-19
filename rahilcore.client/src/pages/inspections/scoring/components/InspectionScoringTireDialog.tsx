
import { useState } from "react";
import { Check, Loader2 } from "lucide-react";

import type {
    InspectionItemUpdateRequest,
    InspectionScoringSubsection,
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
import { Input } from "../../../../components/ui/input";
import { Textarea } from "../../../../components/ui/textarea";

import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "../../../../components/ui/select";

interface InspectionScoringTireDialogProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    subsection: InspectionScoringSubsection | null;
    editedItems: Record<number, InspectionItemUpdateRequest>;
    onSubmit: (
        updates: {
            resultId: number;
            request: InspectionItemUpdateRequest;
        }[]
    ) => Promise<void>;
}

export default function InspectionScoringTireDialog({
    open,
    onOpenChange,
    subsection,
    editedItems,
    onSubmit,
}: InspectionScoringTireDialogProps) {
    if (!subsection) return null;

    return (
        <TireDialogForm
            key={`${subsection.id}-${open}`}
            open={open}
            onOpenChange={onOpenChange}
            subsection={subsection}
            editedItems={editedItems}
            onSubmit={onSubmit}
        />
    );
}

interface TireDialogFormProps extends InspectionScoringTireDialogProps {
    subsection: InspectionScoringSubsection;
}

function TireDialogForm({
    open,
    onOpenChange,
    subsection,
    editedItems,
    onSubmit,
}: TireDialogFormProps) {
    const [values, setValues] = useState<Record<number, string>>(
        () =>
            Object.fromEntries(
                subsection.items.map((item) => [
                    item.id,
                    item.resultId !== null
                        ? editedItems[item.resultId]?.value ?? item.value ?? ""
                        : item.value ?? "",
                ])
            )
    );

    const [notes, setNotes] = useState<Record<number, string>>(
        () =>
            Object.fromEntries(
                subsection.items.map((item) => [
                    item.id,
                    item.resultId !== null
                        ? editedItems[item.resultId]?.note ?? item.note ?? ""
                        : item.note ?? "",
                ])
            )
    );

    const [saving, setSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const isValid = subsection.items.every((item) => {
        const value = values[item.id] ?? "";

        if (item.isRequired && !value.trim()) {
            return false;
        }

        if (
            item.inputType === "SELECT" &&
            value &&
            !item.options.some((option) => option.value === value)
        ) {
            return false;
        }

        return true;
    });

    const canSave =
        isValid &&
        subsection.items.every((item) => item.resultId !== null) &&
        !saving;

    const handleSave = async () => {
        if (!canSave) return;

        try {
            setSaving(true);
            setError(null);

            const updates = subsection.items.map((item) => ({
                resultId: item.resultId!,
                request: {
                    value: values[item.id] ?? "",
                    note: item.haveNote
                        ? notes[item.id]?.trim() || null
                        : null,
                },
            }));

            await onSubmit(updates);

            onOpenChange(false);
        } catch (err) {
            setError(
                err instanceof Error
                    ? err.message
                    : "Failed to update tire inspection."
            );
        } finally {
            setSaving(false);
        }
    };

    const handleOpenChange = (nextOpen: boolean) => {
        if (saving) return;
        onOpenChange(nextOpen);
    };

    return (
        <Dialog open={open} onOpenChange={handleOpenChange}>
            <DialogContent className="max-h-[85vh] overflow-y-auto sm:max-w-xl">
                <DialogHeader>
                    <DialogTitle>{subsection.name}</DialogTitle>
                    <DialogDescription>
                        Update tire inspection results.
                    </DialogDescription>
                </DialogHeader>

                <div className="space-y-5 py-2">
                    {subsection.items
                        .slice()
                        .sort((a, b) => a.sortNo - b.sortNo)
                        .map((item) => (
                            <div key={item.id} className="space-y-2">
                                <div className="flex items-center justify-between gap-2">
                                    <label
                                        htmlFor={`tire-item-${item.id}`}
                                        className="text-sm font-medium"
                                    >
                                        {item.name}
                                    </label>

                                    {item.isRequired && (
                                        <span className="text-xs text-destructive">
                                            Required
                                        </span>
                                    )}
                                </div>

                                {item.description && (
                                    <p className="text-xs text-muted-foreground">
                                        {item.description}
                                    </p>
                                )}

                                {item.inputType === "TEXT" && (
                                    <Input
                                        id={`tire-item-${item.id}`}
                                        value={values[item.id] ?? ""}
                                        onChange={(event) => {
                                            setValues((prev) => ({
                                                ...prev,
                                                [item.id]: event.target.value,
                                            }));
                                        }}
                                        placeholder={`Enter ${item.name.toLowerCase()}...`}
                                        disabled={saving}
                                    />
                                )}

                                {item.inputType === "SELECT" && (
                                    <Select
                                        value={values[item.id] ?? ""}
                                        onValueChange={(value) => {
                                            setValues((prev) => ({
                                                ...prev,
                                                [item.id]: value ?? "",
                                            }));
                                        }}
                                        disabled={saving}
                                    >
                                        <SelectTrigger id={`tire-item-${item.id}`}>
                                            <SelectValue
                                                placeholder={`Select ${item.name.toLowerCase()}`}
                                            />
                                        </SelectTrigger>

                                        <SelectContent>
                                            {item.options
                                                .slice()
                                                .sort((a, b) => a.sortNo - b.sortNo)
                                                .map((option) => (
                                                    <SelectItem
                                                        key={option.value}
                                                        value={option.value}
                                                    >
                                                        {option.label}
                                                    </SelectItem>
                                                ))}
                                        </SelectContent>
                                    </Select>
                                )}

                                {item.haveNote && (
                                    <Textarea
                                        value={notes[item.id] ?? ""}
                                        onChange={(event) => {
                                            setNotes((prev) => ({
                                                ...prev,
                                                [item.id]: event.target.value,
                                            }));
                                        }}
                                        placeholder="Enter note..."
                                        rows={2}
                                        disabled={saving}
                                        className="resize-y"
                                    />
                                )}
                            </div>
                        ))}

                    {error && (
                        <div className="rounded-md border border-destructive/30 bg-destructive/5 px-3 py-2">
                            <p className="text-sm text-destructive">
                                {error}
                            </p>
                        </div>
                    )}
                </div>

                <DialogFooter>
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
                        disabled={!canSave}
                        onClick={handleSave}
                    >
                        {saving ? (
                            <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                        ) : (
                            <Check className="mr-2 h-4 w-4" />
                        )}
                        {saving ? "Saving..." : "Save"}
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    );
}
