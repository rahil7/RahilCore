import { toast } from "sonner";
import { useState } from "react";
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

import { Check, Loader2 } from "lucide-react";

export interface InspectionItemUpdateRequest {
    value: string;
    note: string | null;
}

interface InspectionScoringItemDialogProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    item: InspectionScoringItem | null;
    onSubmit: (
        resultId: number,
        request: InspectionItemUpdateRequest
    ) => Promise<void>;
}

export default function InspectionScoringItemDialog({
    open,
    onOpenChange,
    item,
    onSubmit,
}: InspectionScoringItemDialogProps) {
    if (!item) return null;

    return (
        <ChoiceItemDialogForm
            key={`${item.id}-${item.value ?? ""}-${item.note ?? ""}-${open}`}
            open={open}
            onOpenChange={onOpenChange}
            item={item}
            onSubmit={onSubmit}
        />
    );
}

interface ChoiceItemDialogFormProps extends InspectionScoringItemDialogProps {
    item: InspectionScoringItem;
}

function ChoiceItemDialogForm({
    open,
    onOpenChange,
    item,
    onSubmit,
}: ChoiceItemDialogFormProps) {
    const [value, setValue] = useState(item.value ?? "");
    const [note, setNote] = useState(item.note ?? "");
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const isValid =
        (!item.isRequired || value.trim().length > 0) &&
        (
            !value ||
            item.options.some((option) => option.value === value)
        );

    const canSave = isValid && item.resultId !== null && !saving;

    const handleSave = async () => {
        if (!isValid || saving) return;

        if (item.resultId === null) {
            setError("Inspection result ID tidak ditemukan.");
            return;
        }

        try {
            setSaving(true);
            setError(null);

            await onSubmit(item.resultId, {
                value,
                note: item.haveNote ? note.trim() || null : null,
            });

            toast.success(`${item.name} berhasil diupdate.`);

            onOpenChange(false);
        } catch (err) {
            setError(
                err instanceof Error
                    ? err.message
                    : "Failed to update inspection item."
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
            <DialogContent className="sm:max-w-lg">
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
                    <div className="space-y-3">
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
                            {item.options
                                .slice()
                                .sort((a, b) => a.sortNo - b.sortNo)
                                .map((option) => {
                                    const selected = value === option.value;

                                    return (
                                        <button
                                            key={option.value}
                                            type="button"
                                            disabled={saving}
                                            onClick={() => {
                                                setValue(option.value);
                                                setError(null);
                                            }}
                                            aria-pressed={selected}
                                            className={`
                                                flex min-h-11 w-full items-center
                                                justify-between gap-2 rounded-lg
                                                border px-3 py-2 text-sm
                                                transition-colors
                                                disabled:cursor-not-allowed
                                                disabled:opacity-50
                                                ${
                                                    selected
                                                        ? "border-primary bg-primary/5 font-medium text-primary"
                                                        : "hover:bg-muted"
                                                }
                                            `}
                                        >
                                            <span className="text-left">
                                                {option.label}
                                            </span>

                                            {selected && (
                                                <Check className="h-4 w-4 shrink-0" />
                                            )}
                                        </button>
                                    );
                                })}
                        </div>

                        {item.options.length === 0 && (
                            <p className="text-sm text-muted-foreground">
                                No options configured for this item.
                            </p>
                        )}
                    </div>

                    {/* Note */}
                    {item.haveNote && (
                        <div className="space-y-2">
                            <label
                                htmlFor="inspection-item-note"
                                className="text-sm font-medium"
                            >
                                Note
                            </label>

                            <Textarea
                                id="inspection-item-note"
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

                    {/* Error */}
                    {error && (
                        <div className="rounded-md border border-destructive/30 bg-destructive/5 px-3 py-2">
                            <p className="text-sm text-destructive">
                                {error}
                            </p>
                        </div>
                    )}
                </div>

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
                        disabled={!canSave}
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
