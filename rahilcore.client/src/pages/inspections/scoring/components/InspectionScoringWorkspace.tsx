
import { useState } from "react";
import { Plus, RefreshCw } from "lucide-react";

import type {
    DamageAddRequest,
    DamageUpdateRequest,
    InspectionScoringDamage,
    InspectionScoringResult,
} from "../../../../types/inspection";

import { Button } from "../../../../components/ui/button";

import { inspectionService } from "../../../../services/inspection-service";
import InspectionPointsTab from "./InspectionPointsTab";
import InspectionScoringDamageList from "./InspectionScoringDamageList";
import type { DamageFormData } from "../dialogs/InspectionScoringDamageDialog";
import InspectionScoringDamageDialog from "../dialogs/InspectionScoringDamageDialog";

interface InspectionScoringWorkspaceProps {
    inspectionId: number;
    scoringResults: InspectionScoringResult | null;
    loading: boolean;
    error: string | null;
    onRefresh: () => Promise<void>;
    readOnly: boolean;
}

type WorkspaceTab = {
    id: number | "damage-list";
    label: string;
};

const groupTabLabels: Record<string, string> = {
    "titik inspeksi": "Inspection Points",
    "inspection points": "Inspection Points",
    "ceklist verifikasi": "Verification Checklist",
    "checklist verifikasi": "Verification Checklist",
    "verification checklist": "Verification Checklist",
    "dokumen": "Documents",
    "documents": "Documents",
    "foto": "Photos",
    "photos": "Photos",
};

export default function InspectionScoringWorkspace({
    inspectionId,
    scoringResults,
    loading,
    error,
    onRefresh,
    readOnly
}: InspectionScoringWorkspaceProps) {
    const groups = scoringResults?.inspectionGroup ?? [];

    const workspaceTabs: WorkspaceTab[] = [
        ...groups.map((group) => ({
            id: group.id,
            label:
                groupTabLabels[group.name.trim().toLowerCase()] ??
                group.name,
        })),
        {
            id: "damage-list",
            label: "Damage List",
        },
    ];

    const [activeTab, setActiveTab] = useState<WorkspaceTab["id"] | null>(null);

    const selectedTab =
        activeTab &&
            workspaceTabs.some((tab) => tab.id === activeTab)
            ? activeTab
            : workspaceTabs[0]?.id ?? "damage-list";

    const activeGroup = groups.find(
        (group) => group.id === selectedTab
    );

    // Damage List State
    const [damages, setDamages] = useState<InspectionScoringDamage[]>([]);
    const [damageLoading, setDamageLoading] = useState(false);
    const [damageError, setDamageError] = useState<string | null>(null);
    const [damageLoaded, setDamageLoaded] = useState(false);

    // Fetch Damage List
    const fetchScoringDamages = async () => {
        try {
            setDamageLoading(true);
            setDamageError(null);

            const response =
                await inspectionService.getScoringDamages(inspectionId);

            if (!response.success || !response.data) {
                throw new Error(
                    response.message || "Failed to load damage list."
                );
            }

            setDamages(response.data);
            setDamageLoaded(true);
        } catch (err) {
            console.error("Failed to fetch scoring damages:", err);

            setDamageError(
                err instanceof Error
                    ? err.message
                    : "Failed to load damage list."
            );
        } finally {
            setDamageLoading(false);
        }
    };

    // Tab Change
    const handleTabChange = (tabId: WorkspaceTab["id"]) => {
        setActiveTab(tabId);

        if (tabId === "damage-list" && !damageLoaded) {
            void fetchScoringDamages();
        }
    };

    const [damageDialogOpen, setDamageDialogOpen] = useState(false);
    const [editingDamage, setEditingDamage] = useState<InspectionScoringDamage | null>(null);

    const handleAddDamage = () => {
        setEditingDamage(null);
        setDamageDialogOpen(true);
    };

    const handleEditDamage = (damage: InspectionScoringDamage) => {
        setEditingDamage(damage);
        setDamageDialogOpen(true);
    };

    const handleDamageSubmit = async (data: DamageFormData) => {
        if (editingDamage) {
            const request: DamageUpdateRequest = {
                formItemId: data.formItemId,
                damageNoteId: data.damageNoteId,
                note: data.note,
                isActive: data.isActive,
                ...(data.file ? { file: data.file } : {}),
            };

            const response = await inspectionService.updateDamage(
                inspectionId,
                editingDamage.id,
                request
            );

            if (!response.success) {
                throw new Error(
                    response.message || "Failed to update damage."
                );
            }
        } else {
            if (!data.file) {
                throw new Error("Damage photo is required.");
            }

            const request: DamageAddRequest = {
                damageAreaId: data.damageAreaId,
                formItemId: data.formItemId,
                damageNoteId: data.damageNoteId,
                note: data.note,
                file: data.file,
            };

            const response = await inspectionService.createDamage(
                inspectionId,
                request
            );

            if (!response.success) {
                throw new Error(
                    response.message || "Failed to add damage."
                );
            }
        }

        await fetchScoringDamages();
    };

    return (
        <div className="mt-4 space-y-5 rounded-xl border bg-card p-5">
            {/* Header / Tabs */}
            <div className="flex flex-wrap items-center justify-between gap-3 border-b pb-3">
                <div className="flex flex-wrap items-center gap-1">
                    {workspaceTabs.map((tab) => (
                        <button
                            key={tab.id}
                            type="button"
                            onClick={() => handleTabChange(tab.id)}
                            className={`rounded-md px-3 py-2 text-sm font-medium transition-colors ${selectedTab === tab.id
                                ? "bg-primary text-primary-foreground"
                                : "text-muted-foreground hover:bg-muted hover:text-foreground"
                                }`}
                        >
                            {tab.label}
                        </button>
                    ))}
                </div>

                {/* Refresh Scoring Results */}
                <Button
                    type="button"
                    variant="outline"
                    size="sm"
                    onClick={() => void onRefresh()}
                    disabled={loading}
                >
                    <RefreshCw
                        className={`mr-2 h-3.5 w-3.5 ${loading ? "animate-spin" : ""
                            }`}
                    />
                    Refresh
                </Button>
            </div>

            {/* Loading */}
            {loading && !scoringResults && (
                <div className="py-10 text-center text-sm text-muted-foreground">
                    Loading inspection scoring results...
                </div>
            )}

            {/* Error */}
            {error && (
                <div className="flex flex-wrap items-center justify-between gap-3 rounded-lg border border-red-200 bg-red-50 p-3">
                    <p className="text-sm text-red-700">
                        {error}
                    </p>

                    <Button
                        type="button"
                        variant="outline"
                        size="sm"
                        onClick={() => void onRefresh()}
                        disabled={loading}
                    >
                        Try Again
                    </Button>
                </div>
            )}

            {/* Tab Content */}
            {scoringResults && (
                <div>
                    {/* Inspection Points */}
                    {selectedTab !== "damage-list" && activeGroup && (
                        <InspectionPointsTab
                            key={activeGroup.id}
                            inspectionId={inspectionId}
                            group={activeGroup}
                            readOnly={readOnly}
                        />
                    )}

                    {/* Damage List */}
                    {selectedTab === "damage-list" && (
                        <div className="space-y-3">
                            {/* Damage List Header */}
                            <div className="flex items-center justify-between gap-3">
                                <div>
                                    <p className="text-sm font-medium">
                                        Damage List
                                    </p>

                                    <p className="text-xs text-muted-foreground">
                                        {damageLoaded
                                            ? `${damages.length} recorded damages`
                                            : "Recorded damages"}
                                    </p>
                                </div>

                                <div className="flex items-center gap-2">
                                    {!readOnly && (
                                        <Button
                                            type="button"
                                            size="sm"
                                            onClick={handleAddDamage}
                                        >
                                            <Plus className="mr-2 h-3.5 w-3.5" />
                                            Add Damage
                                        </Button>
                                    )}

                                    <Button
                                        type="button"
                                        variant="outline"
                                        size="sm"
                                        onClick={() => void fetchScoringDamages()}
                                        disabled={damageLoading}
                                    >
                                        <RefreshCw
                                            className={`mr-2 h-3.5 w-3.5 ${damageLoading ? "animate-spin" : ""
                                                }`}
                                        />
                                        Refresh
                                    </Button>
                                </div>
                            </div>

                            {/* Loading */}
                            {damageLoading && (
                                <div className="py-10 text-center text-sm text-muted-foreground">
                                    Loading damage list...
                                </div>
                            )}

                            {/* Error */}
                            {damageError && (
                                <div className="rounded-lg border border-red-200 bg-red-50 p-4">
                                    <p className="text-sm text-red-700">
                                        {damageError}
                                    </p>

                                    <Button
                                        type="button"
                                        variant="outline"
                                        size="sm"
                                        className="mt-3"
                                        onClick={() =>
                                            void fetchScoringDamages()
                                        }
                                        disabled={damageLoading}
                                    >
                                        Try Again
                                    </Button>
                                </div>
                            )}

                            {/* Data */}
                            {!damageLoading &&
                                !damageError &&
                                damageLoaded && (
                                    <InspectionScoringDamageList
                                        inspectionId={inspectionId}
                                        damages={damages}
                                        readOnly={readOnly}
                                        onEdit={handleEditDamage}
                                    />
                                )}

                            {/* Initial State */}
                            {!damageLoading &&
                                !damageLoaded &&
                                !damageError && (
                                    <div className="py-10 text-center text-sm text-muted-foreground">
                                        Select Damage List to load data.
                                    </div>
                                )}
                        </div>
                    )}
                </div>
            )}

            {/* Initial Empty State */}
            {!loading && !error && !scoringResults && (
                <div className="py-10 text-center text-sm text-muted-foreground">
                    No scoring results available.
                </div>
            )}

            <InspectionScoringDamageDialog
                open={damageDialogOpen}
                onOpenChange={setDamageDialogOpen}
                inspectionId={inspectionId}
                damage={editingDamage}
                onSubmit={handleDamageSubmit}
            />
        </div>
    );
}
