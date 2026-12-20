import { toast } from "sonner";
import { useEffect, useState } from "react";
import { Check, Loader2 } from "lucide-react";

import type {
    InspectionItemUpdateRequest,
    InspectionScoringSubsection,
    InspectionTierOptions,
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
import { inspectionService } from "../../../../services/inspection-service";
import { FormSelect } from "../../../../components/common/FormSelect";
import { FormInput } from "../../../../components/common/FormInput";
import { FormTextarea } from "../../../../components/common/FormTextarea";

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
    const [saving, setSaving] = useState(false);
    const [loadingOptions, setLoadingOptions] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const [tierOptions, setTierOptions] = useState<InspectionTierOptions | null>(null);

    // Initialize values from editedItems or original item values
    const [values, setValues] = useState<Record<number, string>>(
        () =>
            Object.fromEntries(
                subsection.items.map((item) => [
                    item.id,
                    item.resultId !== null
                        ? editedItems[item.resultId]?.value ??
                        item.value ??
                        ""
                        : item.value ?? "",
                ])
            ) as Record<number, string>
    );

    const [note, setNote] = useState(() => {
        return (
            subsection.items
                .map((item) =>
                    item.resultId !== null
                        ? editedItems[item.resultId]?.note ?? item.note
                        : item.note
                )
                .find((value) => value?.trim()) ?? ""
        );
    });

    // Load tire dropdown options
    useEffect(() => {
        if (!open) return;

        let active = true;

        const fetchOptions = async () => {
            try {
                setLoadingOptions(true);
                setError(null);

                const response = await inspectionService.getTierOptions();

                if (active && response.success) {
                    setTierOptions(response.data);
                } else if (active) {
                    setError("Failed to load tire options.");
                }
            } catch (err) {
                if (active) {
                    setError(
                        err instanceof Error
                            ? err.message
                            : "Failed to load tire options."
                    );
                }
            } finally {
                if (active) {
                    setLoadingOptions(false);
                }
            }
        };

        fetchOptions();

        return () => {
            active = false;
        };
    }, [open]);

    // Get options based on inspection item name
    const getItemOptions = (item: (typeof subsection.items)[number]) => {
        switch (item.name) {
            case "Tipe Velg":
                return tierOptions?.velgTypes ?? [];

            case "Merek Ban":
                return tierOptions?.tierBrands ?? [];

            default:
                return [];
        }
    };

    // Normalize SELECT values to option ID.
    // Supports existing values stored as either ID or name.
    const getNormalizedValue = (
        item: (typeof subsection.items)[number]
    ): string => {
        const currentValue = values[item.id] ?? "";

        if (!currentValue || item.inputType !== "SELECT") {
            return currentValue;
        }

        const selectedOption = getItemOptions(item).find(
            (option) =>
                String(option.id) === currentValue ||
                option.name === currentValue
        );

        return selectedOption
            ? String(selectedOption.id)
            : currentValue;
    };

    // Validate all items
    const isValid = subsection.items.every((item) => {
        const value = values[item.id] ?? "";

        if (item.isRequired && !value.trim()) {
            return false;
        }

        if (item.inputType === "SELECT" && value) {
            const options = getItemOptions(item);

            if (
                !options.some(
                    (option) => String(option.id) === value
                )
            ) {
                return false;
            }
        }

        return true;
    });

    const canSave =
        isValid &&
        !loadingOptions &&
        tierOptions !== null &&
        subsection.items.every((item) => item.resultId !== null) &&
        !saving;

    // Save all tire items
    const handleSave = async () => {
        if (!canSave) return;


        try {
            setSaving(true);
            setError(null);

            const updates = subsection.items
                .filter((item) => {
                    const currentValue = getNormalizedValue(item);

                    const originalValue =
                        item.resultId !== null
                            ? editedItems[item.resultId]?.value ?? item.value ?? ""
                            : item.value ?? "";

                    const originalNote =
                        item.resultId !== null
                            ? editedItems[item.resultId]?.note ?? item.note ?? ""
                            : item.note ?? "";

                    const currentNote = note.trim();

                    return (
                        currentValue !== originalValue ||
                        currentNote !== originalNote.trim()
                    );
                })
                .map((item) => ({
                    resultId: item.resultId!,
                    request: {
                        value: getNormalizedValue(item),
                        note: note.trim() || null,
                    },
                }));

            if (updates.length === 0) {
                toast.warning("Tidak ada perubahan data.");
                return;
            }

            await onSubmit(updates);

            toast.success(`Ban ${subsection.name} berhasil diupdate.`);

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
                        .map((item) => {
                            const options = getItemOptions(item);

                            return (
                                <div key={item.id} className="space-y-2">

                                    {item.description && (
                                        <p className="text-xs text-muted-foreground">
                                            {item.description}
                                        </p>
                                    )}

                                    {/* Number Input */}
                                    {item.inputType === "TEXT" && (
                                        <FormInput
                                            label={item.name}
                                            type="number"
                                            value={values[item.id] ?? ""}
                                            onChange={(event) => {
                                                setValues((prev) => ({
                                                    ...prev,
                                                    [item.id]: event.target.value,
                                                }));
                                            }}
                                            placeholder={`Enter ${item.name.toLowerCase()}...`}
                                            disabled={saving}
                                            required={item.isRequired}
                                        />
                                    )}

                                    {/* Select Input */}
                                    {item.inputType === "SELECT" && (
                                        <FormSelect
                                            label={item.name}
                                            placeholder={`Pilih ${item.name.toLowerCase()}`}
                                            options={options.map((option) => ({
                                                value: String(option.id),
                                                label: option.name,
                                            }))}
                                            value={getNormalizedValue(item)}
                                            onValueChange={(value) => {
                                                setValues((prev) => ({
                                                    ...prev,
                                                    [item.id]: value ?? "",
                                                }));
                                            }}
                                            disabled={saving || loadingOptions}
                                            required={item.isRequired}
                                        />
                                    )}
                                </div>
                            );
                        })}

                    <FormTextarea
                        label="Catatan"
                        placeholder="Tambahkan catatan"
                        value={note}
                        onChange={(event) => setNote(event.target.value)}
                        rows={3}
                        disabled={saving}
                    />

                    {/* Error */}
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
