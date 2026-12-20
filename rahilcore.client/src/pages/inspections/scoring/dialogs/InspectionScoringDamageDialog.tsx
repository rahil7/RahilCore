
import { useEffect, useState } from "react";
import { Check, Loader2 } from "lucide-react";

import type {
    DamageOptions,
    InspectionScoringDamage,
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
import { FormInput } from "../../../../components/common/FormInput";
import { FormTextarea } from "../../../../components/common/FormTextarea";
import { inspectionService } from "../../../../services/inspection-service";

export  interface DamageFormData {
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
        <DamageDialogForm
            key={`${damage?.id ?? "new"}-${open}`}
            open={open}
            onOpenChange={onOpenChange}
            inspectionId={inspectionId}
            damage={damage}
            onSubmit={onSubmit}
        />
    );
}

function DamageDialogForm({
    open,
    onOpenChange,
    inspectionId,
    damage,
    onSubmit,
}: InspectionScoringDamageDialogProps) {
    const isEdit = damage !== null;

    const [options, setOptions] = useState<DamageOptions | null>(null);
    const [itemOptions, setItemOptions] = useState<
        { id: number; name: string }[]
    >([]);

    const [areaId, setAreaId] = useState(
        damage?.damageAreaId ? String(damage.damageAreaId) : ""
    );
    const [itemId, setItemId] = useState(
        damage ? String(damage.formItemId) : ""
    );
    const [noteId, setNoteId] = useState(
        damage ? String(damage.noteId) : ""
    );
    const [note, setNote] = useState(damage?.note ?? "");
    const [file, setFile] = useState<File | null>(null);
    const [isActive, setIsActive] = useState(damage?.isActive ?? true);

    const [loadingOptions, setLoadingOptions] = useState(false);
    const [loadingItems, setLoadingItems] = useState(false);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);

    // Load damage options
    useEffect(() => {
        if (!open) return;

        let active = true;

        const loadOptions = async () => {
            try {
                setLoadingOptions(true);
                setError(null);

                const response = await inspectionService.getDamageOptions();

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message || "Failed to load damage options."
                    );
                }

                if (active) {
                    setOptions(response.data);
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
                if (active) setLoadingOptions(false);
            }
        };

        void loadOptions();

        return () => {
            active = false;
        };
    }, [open]);

    // Load items based on selected damage area
    useEffect(() => {
        if (!open || !areaId) return;

        let active = true;

        const loadItems = async () => {
            try {
                setLoadingItems(true);
                setError(null);

                const response = await inspectionService.getDamageAreaItems(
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
                if (active) setLoadingItems(false);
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
        setLoadingItems(false);
        setError(null);
    };

    const handleSave = async () => {
        if (!areaId || !itemId || !noteId) {
            setError("Please complete all required fields.");
            return;
        }

        if (!isEdit && !file) {
            setError("Please select a damage photo.");
            return;
        }

        try {
            setSaving(true);
            setError(null);

            await onSubmit({
                damageAreaId: Number(areaId),
                formItemId: Number(itemId),
                damageNoteId: Number(noteId),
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

    const handleOpenChange = (nextOpen: boolean) => {
        if (saving) return;
        onOpenChange(nextOpen);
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

                handleOpenChange(nextOpen);
            }}
        >
            <DialogContent className="max-h-[85vh] overflow-y-auto sm:max-w-xl">
                <DialogHeader>
                    <DialogTitle>
                        {isEdit ? "Edit Damage" : "Add Damage"}
                    </DialogTitle>

                    <DialogDescription>
                        {isEdit
                            ? "Update the recorded damage information."
                            : "Add a new damage record to this inspection."}
                    </DialogDescription>
                </DialogHeader>

                <div className="space-y-5 py-2">
                    {isEdit ? (
                        <div className="space-y-2">
                            <p className="text-sm font-medium">
                                Damage Area
                            </p>
                            <div className="rounded-md border bg-muted/40 px-3 py-2 text-sm">
                                {damage?.damageAreaName ?? damage?.damageAreaId}
                            </div>
                            <p className="text-xs text-muted-foreground">
                                Damage Area cannot be changed. Create a new
                                damage record to use another area.
                            </p>
                        </div>
                    ) : (
                        <FormSelect
                            label="Damage Area"
                            placeholder="Select damage area"
                            options={(options?.damageAreas ?? []).map(
                                (item) => ({
                                    value: String(item.id),
                                    label: item.name,
                                })
                            )}
                            value={areaId}
                            onValueChange={handleAreaChange}
                            disabled={saving || loadingOptions}
                            loading={loadingOptions}
                            required
                        />
                    )}

                    <FormSelect
                        label="Damage Item"
                        placeholder={
                            !areaId
                                ? "Select damage area first"
                                : loadingItems
                                    ? "Loading damage items..."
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
                            !areaId ||
                            loadingItems
                        }
                        loading={loadingItems}
                        required
                    />

                    <FormSelect
                        label="Damage Note"
                        placeholder="Select damage note"
                        options={(options?.damageNotes ?? []).map(
                            (item) => ({
                                value: String(item.id),
                                label: item.name,
                                description: item.description ?? undefined,
                            })
                        )}
                        value={noteId}
                        onValueChange={(value) => setNoteId(value ?? "")}
                        disabled={saving || loadingOptions}
                        loading={loadingOptions}
                        required
                    />

                    <FormTextarea
                        label="Note"
                        placeholder="Enter additional damage details..."
                        value={note}
                        onChange={(event) => setNote(event.target.value)}
                        rows={3}
                        disabled={saving}
                    />

                    <FormInput
                        label="Damage Photo"
                        type="file"
                        accept="image/jpeg,image/png,image/jpg"
                        onChange={(event) =>
                            setFile(event.target.files?.[0] ?? null)
                        }
                        disabled={saving}
                        required={!isEdit}
                    />

                    {file && (
                        <p className="text-xs text-muted-foreground">
                            Selected: {file.name}
                        </p>
                    )}

                    {isEdit && (
                        <FormSelect
                            label="Status"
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
                            value={String(isActive)}
                            onValueChange={(value) =>
                                setIsActive(value === "true")
                            }
                            disabled={saving}
                        />
                    )}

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
                        disabled={saving || loadingOptions || loadingItems}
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
