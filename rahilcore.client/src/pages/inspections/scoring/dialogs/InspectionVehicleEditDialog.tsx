
import { useEffect, useRef, useState } from "react";
import type { ChangeEvent } from "react";
import {
    CalendarDays,
    Check,
    ImagePlus,
    Loader2,
    RotateCcw,
    RotateCw,
} from "lucide-react";
import { format, parseISO } from "date-fns";

import type {
    InspectionVehicle,
    InspectionVehicleUpdateRequest,
    InspectionVehicleOptions,
} from "../../../../types/inspection";
import type { FilterOption } from "../../../../types/common";

import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "../../../../components/ui/dialog";
import { Button } from "../../../../components/ui/button";
import { FormInput } from "../../../../components/common/FormInput";
import { FormSelect } from "../../../../components/common/FormSelect";
import { FormTextarea } from "../../../../components/common/FormTextarea";
import {
    Popover,
    PopoverContent,
    PopoverTrigger,
} from "../../../../components/ui/popover";
import { Calendar } from "../../../../components/ui/calendar";

import { inspectionService } from "../../../../services/inspection-service";
import { vehicleService } from "../../../../services/vehicle-service";

interface InspectionVehicleEditDialogProps {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    vehicle: InspectionVehicle;
    photoUrl?: string | null;
    onSubmit: (
        data: InspectionVehicleUpdateRequest
    ) => Promise<void>;
}

type VehicleForm = {
    plateNo: string;
    yearOfManufacture: string;
    vin: string;
    engineNo: string;
    taxExpiryDate: string;
    odometer: string;
    engineCapacity: string;
    firstOwnership: string;
    brandId: string;
    modelId: string;
    variantId: string;
    exteriorColorId: string;
    bodyTypeId: string;
    interiorColorId: string;
    interiorMaterialId: string;
    fuelTypeId: string;
    transmissionId: string;
    ownershipTypeId: string;
};

const CURRENT_YEAR = new Date().getFullYear();

const createInitialForm = (
    vehicle: InspectionVehicle
): VehicleForm => ({
    plateNo: vehicle.plateNo ?? "",
    yearOfManufacture:
        vehicle.yearOfManufacture?.toString() ?? "",
    vin: vehicle.vin ?? "",
    engineNo: vehicle.engineNo ?? "",
    taxExpiryDate: vehicle.taxExpiryDate?.slice(0, 10) ?? "",
    odometer: vehicle.odometer?.toString() ?? "",
    engineCapacity: vehicle.engineCapacity?.toString() ?? "",
    firstOwnership:
        vehicle.firstOwnership == null
            ? ""
            : String(vehicle.firstOwnership),
    brandId: vehicle.brandId?.toString() ?? "",
    modelId: vehicle.modelId?.toString() ?? "",
    variantId: vehicle.variantId?.toString() ?? "",
    exteriorColorId: vehicle.exteriorColorId?.toString() ?? "",
    bodyTypeId: vehicle.bodyTypeId?.toString() ?? "",
    interiorColorId: vehicle.interiorColorId?.toString() ?? "",
    interiorMaterialId:
        vehicle.interiorMaterialId?.toString() ?? "",
    fuelTypeId: vehicle.fuelTypeId?.toString() ?? "",
    transmissionId: vehicle.transmissionId?.toString() ?? "",
    ownershipTypeId: vehicle.ownershipTypeId?.toString() ?? "",
});

const toOptions = (items: FilterOption[] | undefined) =>
    (items ?? []).map((item) => ({
        value: String(item.id),
        label: item.name,
    }));

const yearOptions = Array.from(
    { length: CURRENT_YEAR - 1999 + 1 },
    (_, index) => {
        const year = CURRENT_YEAR - index;

        return {
            value: String(year),
            label: String(year),
        };
    }
);

const formatNumberInput = (value: string): string => {
    const digits = value.replace(/\D/g, "");

    if (!digits) return "";

    return new Intl.NumberFormat("id-ID").format(Number(digits));
};

const parseNumberInput = (value: string): string => {
    return value.replace(/\D/g, "");
};

export default function InspectionVehicleEditDialog({
    open,
    onOpenChange,
    vehicle,
    photoUrl,
    onSubmit,
}: InspectionVehicleEditDialogProps) {
    const fileInputRef = useRef<HTMLInputElement>(null);
    const blobUrlRef = useRef<string | null>(null);

    const [form, setForm] = useState<VehicleForm>(
        () => createInitialForm(vehicle)
    );

    const [initialForm, setInitialForm] =
        useState<VehicleForm>(
            () => createInitialForm(vehicle)
        );

    const [options, setOptions] =
        useState<InspectionVehicleOptions | null>(null);

    const [modelOptions, setModelOptions] =
        useState<FilterOption[]>([]);

    const [variantOptions, setVariantOptions] =
        useState<FilterOption[]>([]);

    const [previewUrl, setPreviewUrl] =
        useState(photoUrl ?? "");

    const [selectedFile, setSelectedFile] =
        useState<File | null>(null);

    const [rotation, setRotation] = useState(0);
    const [note, setNote] = useState("");

    const [loadingOptions, setLoadingOptions] =
        useState(false);

    const [loadingModels, setLoadingModels] =
        useState(false);

    const [loadingVariants, setLoadingVariants] =
        useState(false);

    const [saving, setSaving] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const disabled = saving || loadingOptions;

    const currentPhotoUrl = previewUrl || photoUrl || "";

    // --------------------------------------------------
    // Form helpers
    // --------------------------------------------------

    const setField = <K extends keyof VehicleForm>(
        key: K,
        value: VehicleForm[K]
    ) => {
        setForm((prev) => ({
            ...prev,
            [key]: value,
        }));
    };

    // --------------------------------------------------
    // Dialog open / close
    // --------------------------------------------------

    const handleOpen = () => {
        const initial = createInitialForm(vehicle);

        setForm(initial);
        setInitialForm(initial);

        setNote("");
        setSelectedFile(null);
        setRotation(0);
        setPreviewUrl(photoUrl ?? "");

        setError(null);

        setOptions(null);
        setModelOptions([]);
        setVariantOptions([]);
    };

    const handleClose = () => {
        if (saving) return;

        onOpenChange(false);
    };

    // --------------------------------------------------
    // Load vehicle master options
    // --------------------------------------------------

    useEffect(() => {
        if (!open) return;

        let active = true;

        const loadOptions = async () => {
            try {
                setLoadingOptions(true);
                setError(null);

                const response =
                    await inspectionService.getVehicleOptions();

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message ||
                        "Failed to load vehicle options."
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
                            : "Failed to load vehicle options."
                    );
                }
            } finally {
                if (active) {
                    setLoadingOptions(false);
                }
            }
        };

        void loadOptions();

        return () => {
            active = false;
        };
    }, [open]);

    // --------------------------------------------------
    // Load model lookup
    // --------------------------------------------------

    useEffect(() => {
        if (!open || !form.brandId) return;

        let active = true;

        const loadModels = async () => {
            try {
                setLoadingModels(true);

                const response = await vehicleService.getModelLookup(
                    Number(form.brandId)
                );

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message || "Failed to load models."
                    );
                }

                if (active) {
                    setModelOptions(response.data);
                }
            } catch (err) {
                if (active) {
                    setModelOptions([]);
                    setError(
                        err instanceof Error
                            ? err.message
                            : "Failed to load models."
                    );
                }
            } finally {
                if (active) {
                    setLoadingModels(false);
                }
            }
        };

        void loadModels();

        return () => {
            active = false;
        };
    }, [open, form.brandId]);

    // --------------------------------------------------
    // Load variant lookup
    // --------------------------------------------------

    useEffect(() => {
        if (!open || !form.modelId) return;

        let active = true;

        const loadVariants = async () => {
            try {
                setLoadingVariants(true);

                const response = await vehicleService.getVariantLookup(
                    Number(form.modelId)
                );

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message || "Failed to load variants."
                    );
                }

                if (active) {
                    setVariantOptions(response.data);
                }
            } catch (err) {
                if (active) {
                    setVariantOptions([]);
                    setError(
                        err instanceof Error
                            ? err.message
                            : "Failed to load variants."
                    );
                }
            } finally {
                if (active) {
                    setLoadingVariants(false);
                }
            }
        };

        void loadVariants();

        return () => {
            active = false;
        };
    }, [open, form.modelId]);

    // --------------------------------------------------
    // Revoke generated photo URL
    // --------------------------------------------------

    useEffect(() => {
        return () => {
            if (blobUrlRef.current) {
                URL.revokeObjectURL(blobUrlRef.current);
                blobUrlRef.current = null;
            }
        };
    }, []);

    // --------------------------------------------------
    // Brand / Model / Variant
    // --------------------------------------------------

    const handleBrandChange = (value: string | null) => {
        const nextValue = value ?? "";

        if (nextValue === form.brandId) return;

        setForm((prev) => ({
            ...prev,
            brandId: nextValue,
            modelId: "",
            variantId: "",
        }));

        setModelOptions([]);
        setVariantOptions([]);
        setError(null);
    };

    const handleModelChange = (value: string | null) => {
        const nextValue = value ?? "";

        if (nextValue === form.modelId) return;

        setForm((prev) => ({
            ...prev,
            modelId: nextValue,
            variantId: "",
        }));

        setVariantOptions([]);
        setError(null);
    };

    // --------------------------------------------------
    // Photo
    // --------------------------------------------------

    const handleReplacePhoto = (
        event: ChangeEvent<HTMLInputElement>
    ) => {
        const file = event.target.files?.[0];

        if (!file) return;

        if (!file.type.startsWith("image/")) {
            setError("Please select a valid image file.");
            event.target.value = "";
            return;
        }

        if (file.size > 5 * 1024 * 1024) {
            setError("Photo size must not exceed 5 MB.");
            event.target.value = "";
            return;
        }

        if (blobUrlRef.current) {
            URL.revokeObjectURL(blobUrlRef.current);
        }

        const url = URL.createObjectURL(file);

        blobUrlRef.current = url;

        setPreviewUrl(url);
        setSelectedFile(file);
        setRotation(0);
        setError(null);

        event.target.value = "";
    };

    const handleRotate = (
        direction: "left" | "right"
    ) => {
        setRotation((prev) =>
            direction === "left"
                ? prev - 90
                : prev + 90
        );
    };

    const createRotatedFile = async (): Promise<File> => {
        if (!currentPhotoUrl) {
            throw new Error("Vehicle photo is unavailable.");
        }

        const image = await new Promise<HTMLImageElement>(
            (resolve, reject) => {
                const element = new Image();

                element.onload = () => resolve(element);

                element.onerror = () =>
                    reject(
                        new Error("Failed to load vehicle photo.")
                    );

                element.src = currentPhotoUrl;
            }
        );

        const normalized =
            ((rotation % 360) + 360) % 360;

        const quarterTurn =
            normalized === 90 || normalized === 270;

        const canvas = document.createElement("canvas");

        canvas.width = quarterTurn
            ? image.naturalHeight
            : image.naturalWidth;

        canvas.height = quarterTurn
            ? image.naturalWidth
            : image.naturalHeight;

        const context = canvas.getContext("2d");

        if (!context) {
            throw new Error(
                "Unable to process vehicle photo."
            );
        }

        context.translate(
            canvas.width / 2,
            canvas.height / 2
        );

        context.rotate(
            (normalized * Math.PI) / 180
        );

        context.drawImage(
            image,
            -image.naturalWidth / 2,
            -image.naturalHeight / 2
        );

        const mimeType =
            selectedFile?.type || "image/jpeg";

        const blob = await new Promise<Blob>(
            (resolve, reject) => {
                canvas.toBlob(
                    (result) => {
                        if (!result) {
                            reject(
                                new Error(
                                    "Failed to process vehicle photo."
                                )
                            );
                            return;
                        }

                        resolve(result);
                    },
                    mimeType,
                    0.95
                );
            }
        );

        const originalName =
            selectedFile?.name ?? "vehicle-photo.jpg";

        const baseName =
            originalName.replace(/\.[^.]+$/, "");

        const extension =
            mimeType === "image/png"
                ? ".png"
                : mimeType === "image/webp"
                    ? ".webp"
                    : ".jpg";

        return new File(
            [blob],
            `${baseName}${extension}`,
            {
                type: mimeType,
            }
        );
    };

    // --------------------------------------------------
    // Validation
    // --------------------------------------------------

    const validateForm = (): boolean => {
        const requiredFields: [
            keyof VehicleForm,
            string
        ][] = [
                ["plateNo", "Plate No."],
                ["yearOfManufacture", "Year of Manufacture"],
                ["vin", "VIN"],
                ["engineNo", "Engine No."],
                ["taxExpiryDate", "Tax Expiry Date"],
                ["odometer", "Odometer"],
                ["engineCapacity", "Engine Capacity"],
                ["firstOwnership", "First Ownership"],
                ["brandId", "Brand"],
                ["modelId", "Model"],
                ["variantId", "Variant"],
                ["exteriorColorId", "Exterior Color"],
                ["bodyTypeId", "Body Type"],
                ["interiorColorId", "Interior Color"],
                ["interiorMaterialId", "Interior Material"],
                ["fuelTypeId", "Fuel Type"],
                ["transmissionId", "Transmission"],
                ["ownershipTypeId", "Ownership Type"],
            ];

        for (const [key, label] of requiredFields) {
            if (!form[key].trim()) {
                setError(`${label} is required.`);
                return false;
            }
        }

        const year = Number(form.yearOfManufacture);

        if (
            !Number.isInteger(year) ||
            year < 1999 ||
            year > CURRENT_YEAR
        ) {
            setError(
                `Year of Manufacture must be between 1999 and ${CURRENT_YEAR}.`
            );
            return false;
        }

        const odometer = Number(form.odometer);
        const engineCapacity = Number(form.engineCapacity);

        if (
            !Number.isFinite(odometer) ||
            odometer < 0
        ) {
            setError("Odometer must be a valid number.");
            return false;
        }

        if (
            !Number.isFinite(engineCapacity) ||
            engineCapacity <= 0
        ) {
            setError("Engine Capacity must be greater than zero.");
            return false;
        }

        if (!note.trim()) {
            setError("Note is required.");
            return false;
        }

        return true;
    };

    // --------------------------------------------------
    // Build PATCH payload
    // --------------------------------------------------

    const handleSubmit = async () => {
        if (saving) return;

        setError(null);

        if (!validateForm()) return;

        try {
            setSaving(true);

            const normalizedRotation =
                ((rotation % 360) + 360) % 360;

            const photo =
                normalizedRotation !== 0
                    ? await createRotatedFile()
                    : selectedFile;

            const request: InspectionVehicleUpdateRequest = {
                plateNo:
                    form.plateNo !== initialForm.plateNo
                        ? form.plateNo.trim()
                        : null,

                yearOfManufacture:
                    form.yearOfManufacture !==
                        initialForm.yearOfManufacture
                        ? Number(form.yearOfManufacture)
                        : null,

                vin:
                    form.vin !== initialForm.vin
                        ? form.vin.trim()
                        : null,

                engineNo:
                    form.engineNo !== initialForm.engineNo
                        ? form.engineNo.trim()
                        : null,

                taxExpiryDate:
                    form.taxExpiryDate !==
                        initialForm.taxExpiryDate
                        ? form.taxExpiryDate
                        : null,

                odometer:
                    form.odometer !== initialForm.odometer
                        ? Number(form.odometer)
                        : null,

                engineCapacity:
                    form.engineCapacity !==
                        initialForm.engineCapacity
                        ? Number(form.engineCapacity)
                        : null,

                firstOwnership:
                    form.firstOwnership !==
                        initialForm.firstOwnership
                        ? form.firstOwnership === "true"
                        : null,

                brandId:
                    form.brandId !== initialForm.brandId
                        ? Number(form.brandId)
                        : null,

                modelId:
                    form.modelId !== initialForm.modelId
                        ? Number(form.modelId)
                        : null,

                variantId:
                    form.variantId !== initialForm.variantId
                        ? Number(form.variantId)
                        : null,

                exteriorColorId:
                    form.exteriorColorId !==
                        initialForm.exteriorColorId
                        ? Number(form.exteriorColorId)
                        : null,

                bodyTypeId:
                    form.bodyTypeId !== initialForm.bodyTypeId
                        ? Number(form.bodyTypeId)
                        : null,

                interiorColorId:
                    form.interiorColorId !==
                        initialForm.interiorColorId
                        ? Number(form.interiorColorId)
                        : null,

                interiorMaterialId:
                    form.interiorMaterialId !==
                        initialForm.interiorMaterialId
                        ? Number(form.interiorMaterialId)
                        : null,

                fuelTypeId:
                    form.fuelTypeId !== initialForm.fuelTypeId
                        ? Number(form.fuelTypeId)
                        : null,

                transmissionId:
                    form.transmissionId !==
                        initialForm.transmissionId
                        ? Number(form.transmissionId)
                        : null,

                ownershipTypeId:
                    form.ownershipTypeId !==
                        initialForm.ownershipTypeId
                        ? Number(form.ownershipTypeId)
                        : null,

                photo,
                note: note.trim(),
            };

            const hasFieldChanges =
                Object.entries(request).some(
                    ([key, value]) =>
                        key !== "photo" &&
                        key !== "note" &&
                        value !== null
                );

            if (!hasFieldChanges && !photo) {
                throw new Error(
                    "No vehicle changes to save."
                );
            }

            await onSubmit(request);

            onOpenChange(false);
        } catch (err) {
            setError(
                err instanceof Error
                    ? err.message
                    : "Failed to update vehicle."
            );
        } finally {
            setSaving(false);
        }
    };

    // --------------------------------------------------
    // Render
    // --------------------------------------------------

    return (
        <Dialog
            open={open}
            disablePointerDismissal
            onOpenChange={(nextOpen, eventDetails) => {
                if (saving) {
                    eventDetails.cancel();
                    return;
                }

                if (
                    !nextOpen &&
                    eventDetails.reason === "escape-key"
                ) {
                    eventDetails.cancel();
                    return;
                }

                if (nextOpen) {
                    handleOpen();
                } else {
                    handleClose();
                }
            }}
        >
            <DialogContent
                className="flex max-h-[90dvh] w-[calc(100%-2rem)] flex-col gap-0 overflow-hidden p-0 sm:max-w-3xl"
            >
                <DialogHeader className="shrink-0 border-b px-5 py-4">
                    <DialogTitle>
                        Edit Vehicle
                    </DialogTitle>

                    <DialogDescription>
                        Update vehicle information and provide a reason for the changes.
                    </DialogDescription>
                </DialogHeader>

                <div className="min-h-0 flex-1 overflow-y-auto overscroll-contain px-5 py-5">
                    <div className="space-y-7">

                        {/* Vehicle Information */}

                        <section className="space-y-4">
                            <h3 className="text-sm font-semibold">
                                Vehicle Information
                            </h3>

                            <div className="grid gap-x-4 gap-y-5 sm:grid-cols-2">
                                <FormInput
                                    label="Plate No."
                                    value={form.plateNo}
                                    onChange={(e) =>
                                        setField(
                                            "plateNo",
                                            e.target.value
                                                .toUpperCase()
                                                .replace(
                                                    /[^A-Z0-9 ]/g,
                                                    ""
                                                )
                                        )
                                    }
                                    required
                                    disabled={disabled}
                                />

                                <FormSelect
                                    label="Year of Manufacture"
                                    value={form.yearOfManufacture}
                                    onValueChange={(value) =>
                                        setField(
                                            "yearOfManufacture",
                                            value ?? ""
                                        )
                                    }
                                    options={yearOptions}
                                    placeholder="Select year"
                                    required
                                    disabled={disabled}
                                />

                                <FormSelect
                                    label="Brand"
                                    value={form.brandId}
                                    onValueChange={handleBrandChange}
                                    options={toOptions(options?.brands)}
                                    placeholder="Select brand"
                                    searchPlaceholder="Search brand..."
                                    searchable
                                    required
                                    disabled={disabled}
                                />

                                <FormSelect
                                    label="Model"
                                    value={form.modelId}
                                    onValueChange={handleModelChange}
                                    options={toOptions(modelOptions)}
                                    placeholder={
                                        loadingModels
                                            ? "Loading model..."
                                            : "Select model"
                                    }
                                    searchPlaceholder="Search model..."
                                    searchable
                                    required
                                    disabled={
                                        disabled ||
                                        !form.brandId ||
                                        loadingModels
                                    }
                                />

                                <FormSelect
                                    label="Variant"
                                    value={form.variantId}
                                    onValueChange={(value) =>
                                        setField(
                                            "variantId",
                                            value ?? ""
                                        )
                                    }
                                    options={toOptions(variantOptions)}
                                    placeholder={
                                        loadingVariants
                                            ? "Loading variant..."
                                            : "Select variant"
                                    }
                                    searchPlaceholder="Search variant..."
                                    searchable
                                    required
                                    disabled={
                                        disabled ||
                                        !form.modelId ||
                                        loadingVariants
                                    }
                                />

                                <FormSelect
                                    label="Exterior Color"
                                    value={form.exteriorColorId}
                                    onValueChange={(value) =>
                                        setField(
                                            "exteriorColorId",
                                            value ?? ""
                                        )
                                    }
                                    options={toOptions(options?.colors)}
                                    placeholder="Select exterior color"
                                    required
                                    disabled={disabled}
                                />

                                <FormSelect
                                    label="Body Type"
                                    value={form.bodyTypeId}
                                    onValueChange={(value) =>
                                        setField(
                                            "bodyTypeId",
                                            value ?? ""
                                        )
                                    }
                                    options={toOptions(options?.bodyTypes)}
                                    placeholder="Select body type"
                                    required
                                    disabled={disabled}
                                />

                                <FormSelect
                                    label="Interior Color"
                                    value={form.interiorColorId}
                                    onValueChange={(value) =>
                                        setField(
                                            "interiorColorId",
                                            value ?? ""
                                        )
                                    }
                                    options={toOptions(options?.colors)}
                                    placeholder="Select interior color"
                                    required
                                    disabled={disabled}
                                />

                                <FormSelect
                                    label="Interior Material"
                                    value={form.interiorMaterialId}
                                    onValueChange={(value) =>
                                        setField(
                                            "interiorMaterialId",
                                            value ?? ""
                                        )
                                    }
                                    options={toOptions(options?.materials)}
                                    placeholder="Select interior material"
                                    required
                                    disabled={disabled}
                                />

                                <FormSelect
                                    label="Fuel Type"
                                    value={form.fuelTypeId}
                                    onValueChange={(value) =>
                                        setField(
                                            "fuelTypeId",
                                            value ?? ""
                                        )
                                    }
                                    options={toOptions(options?.fuelTypes)}
                                    placeholder="Select fuel type"
                                    required
                                    disabled={disabled}
                                />

                                <FormSelect
                                    label="Transmission"
                                    value={form.transmissionId}
                                    onValueChange={(value) =>
                                        setField(
                                            "transmissionId",
                                            value ?? ""
                                        )
                                    }
                                    options={toOptions(options?.transmissions)}
                                    placeholder="Select transmission"
                                    required
                                    disabled={disabled}
                                />

                                <FormInput
                                    label="Engine Capacity (cc)"
                                    type="text"
                                    inputMode="numeric"
                                    value={formatNumberInput(
                                        form.engineCapacity
                                    )}
                                    onChange={(e) =>
                                        setField(
                                            "engineCapacity",
                                            parseNumberInput(
                                                e.target.value
                                            )
                                        )
                                    }
                                    required
                                    disabled={disabled}
                                />

                                <FormInput
                                    label="Odometer (km)"
                                    type="text"
                                    inputMode="numeric"
                                    value={formatNumberInput(
                                        form.odometer
                                    )}
                                    onChange={(e) =>
                                        setField(
                                            "odometer",
                                            parseNumberInput(
                                                e.target.value
                                            )
                                        )
                                    }
                                    required
                                    disabled={disabled}
                                />
                            </div>
                        </section>

                        {/* Vehicle Identification */}

                        <section className="space-y-4">
                            <h3 className="text-sm font-semibold">
                                Vehicle Identification
                            </h3>

                            <div className="grid gap-x-4 gap-y-5 sm:grid-cols-2">
                                <FormInput
                                    label="VIN"
                                    value={form.vin}
                                    onChange={(e) =>
                                        setField("vin", e.target.value.toUpperCase())
                                    }
                                    required
                                    disabled={disabled}
                                />

                                <FormInput
                                    label="Engine No."
                                    value={form.engineNo}
                                    onChange={(e) =>
                                        setField("engineNo", e.target.value.toUpperCase())
                                    }
                                    required
                                    disabled={disabled}
                                />

                                <div className="min-w-0 space-y-1.5">
                                    <label className="block text-sm font-medium">
                                        Tax Expiry Date{" "}
                                        <span className="text-destructive">*</span>
                                    </label>

                                    <Popover>
                                        <PopoverTrigger
                                            disabled={disabled}
                                            className="
                                                flex
                                                h-10
                                                w-full
                                                items-center
                                                justify-between
                                                rounded-md
                                                border
                                                border-input
                                                bg-background
                                                px-3
                                                text-sm
                                                font-normal
                                                text-foreground
                                                shadow-sm
                                                outline-none
                                                transition-colors
                                                hover:bg-accent/50
                                                focus-visible:ring-2
                                                focus-visible:ring-ring
                                                disabled:cursor-not-allowed
                                                disabled:opacity-50
                                            "
                                        >
                                            <span
                                                className={
                                                    form.taxExpiryDate
                                                        ? "text-foreground"
                                                        : "text-muted-foreground"
                                                }
                                            >
                                                {form.taxExpiryDate
                                                    ? format(
                                                        parseISO(form.taxExpiryDate),
                                                        "dd/MM/yyyy"
                                                    )
                                                    : "Select Date"}
                                            </span>

                                            <CalendarDays className="h-4 w-4 shrink-0 text-muted-foreground" />
                                        </PopoverTrigger>

                                        <PopoverContent
                                            className="w-auto p-0"
                                            align="start"
                                            side="bottom"
                                            sideOffset={4}
                                        >
                                            <Calendar
                                                mode="single"
                                                selected={
                                                    form.taxExpiryDate
                                                        ? parseISO(form.taxExpiryDate)
                                                        : undefined
                                                }
                                                onSelect={(date) =>
                                                    setField(
                                                        "taxExpiryDate",
                                                        date
                                                            ? format(date, "yyyy-MM-dd")
                                                            : ""
                                                    )
                                                }
                                            />
                                        </PopoverContent>
                                    </Popover>
                                </div>
                            </div>
                        </section>

                        {/* Ownership */}

                        <section className="space-y-4">
                            <h3 className="text-sm font-semibold">
                                Ownership
                            </h3>

                            <div className="grid gap-x-4 gap-y-5 sm:grid-cols-2">
                                <FormSelect
                                    label="Ownership Type"
                                    value={form.ownershipTypeId}
                                    onValueChange={(value) =>
                                        setField(
                                            "ownershipTypeId",
                                            value ?? ""
                                        )
                                    }
                                    options={toOptions(
                                        options?.ownershipTypes
                                    )}
                                    placeholder="Select ownership type"
                                    required
                                    disabled={disabled}
                                />

                                <FormSelect
                                    label="First Ownership"
                                    value={form.firstOwnership}
                                    onValueChange={(value) =>
                                        setField(
                                            "firstOwnership",
                                            value ?? ""
                                        )
                                    }
                                    options={[
                                        {
                                            value: "true",
                                            label: "Yes",
                                        },
                                        {
                                            value: "false",
                                            label: "No",
                                        },
                                    ]}
                                    required
                                    disabled={disabled}
                                />
                            </div>
                        </section>

                        {/* Vehicle Photo */}

                        <section className="space-y-4">
                            <h3 className="text-sm font-semibold">
                                Vehicle Photo
                            </h3>

                            <div className="flex min-h-48 items-center justify-center overflow-hidden rounded-lg border bg-muted p-3">
                                {currentPhotoUrl ? (
                                    <img
                                        src={currentPhotoUrl}
                                        alt="Vehicle preview"
                                        className="max-h-72 max-w-full object-contain"
                                        style={{
                                            transform: `rotate(${rotation}deg)`,
                                        }}
                                    />
                                ) : (
                                    <div className="flex flex-col items-center gap-2 text-muted-foreground">
                                        <ImagePlus className="h-8 w-8" />

                                        <span className="text-sm">
                                            No vehicle photo available
                                        </span>
                                    </div>
                                )}
                            </div>

                            <div className="flex flex-wrap items-center gap-2">
                                <Button
                                    type="button"
                                    size="icon"
                                    variant="outline"
                                    title="Rotate left"
                                    disabled={
                                        disabled ||
                                        !currentPhotoUrl
                                    }
                                    onClick={() =>
                                        handleRotate("left")
                                    }
                                >
                                    <RotateCcw className="h-4 w-4" />
                                </Button>

                                <Button
                                    type="button"
                                    size="icon"
                                    variant="outline"
                                    title="Rotate right"
                                    disabled={
                                        disabled ||
                                        !currentPhotoUrl
                                    }
                                    onClick={() =>
                                        handleRotate("right")
                                    }
                                >
                                    <RotateCw className="h-4 w-4" />
                                </Button>

                                <Button
                                    type="button"
                                    variant="outline"
                                    disabled={disabled}
                                    onClick={() =>
                                        fileInputRef.current?.click()
                                    }
                                >
                                    <ImagePlus className="mr-2 h-4 w-4" />
                                    Replace Photo
                                </Button>

                                <input
                                    ref={fileInputRef}
                                    type="file"
                                    accept="image/jpeg,image/png,image/webp"
                                    className="hidden"
                                    onChange={handleReplacePhoto}
                                    disabled={disabled}
                                />
                            </div>

                            {selectedFile && (
                                <p className="text-xs text-muted-foreground">
                                    Selected: {selectedFile.name}
                                </p>
                            )}
                        </section>

                        {/* Note */}

                        <section className="space-y-2">
                            <FormTextarea
                                label="Note"
                                placeholder="Enter reason for vehicle changes"
                                value={note}
                                onChange={(e) =>
                                    setNote(e.target.value)
                                }
                                rows={3}
                                required
                                disabled={saving}
                            />
                        </section>

                        {error && (
                            <div className="rounded-md border border-destructive/30 bg-destructive/5 px-3 py-2">
                                <p className="text-sm text-destructive">
                                    {error}
                                </p>
                            </div>
                        )}
                    </div>
                </div>

                <DialogFooter className="mx-0 mb-0 flex-row justify-end border-t bg-muted/30 px-5 py-3">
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
                        disabled={saving || loadingOptions}
                        onClick={handleSubmit}
                    >
                        {saving ? (
                            <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                        ) : (
                            <Check className="mr-2 h-4 w-4" />
                        )}

                        {saving
                            ? "Saving..."
                            : "Save Changes"}
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    );
}
