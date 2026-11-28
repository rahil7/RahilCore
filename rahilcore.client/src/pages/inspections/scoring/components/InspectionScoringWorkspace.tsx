import { useState } from "react";
import type { InspectionScoringResponse } from "../../../../types/inspection";
import InspectionPointsTab from "./InspectionPointsTab";

interface InspectionScoringWorkspaceProps {
    scoring: InspectionScoringResponse;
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
    scoring,
}: InspectionScoringWorkspaceProps) {
    const groups = scoring.inspectionGroup ?? [];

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

    const [activeTab, setActiveTab] = useState<WorkspaceTab["id"]>(
        workspaceTabs[0]?.id ?? "damage-list"
    );

    const activeGroup = groups.find((group) => group.id === activeTab);

    return (
        <div className="rounded-xl border bg-card p-5 mt-4 space-y-5">
            {/* Tabs */}
            <div className="flex flex-wrap items-center gap-1 border-b pb-3">
                {workspaceTabs.map((tab) => (
                    <button
                        key={tab.id}
                        type="button"
                        onClick={() => setActiveTab(tab.id)}
                        className={`rounded-md px-3 py-2 text-sm font-medium transition-colors ${activeTab === tab.id
                                ? "bg-primary text-primary-foreground"
                                : "text-muted-foreground hover:bg-muted hover:text-foreground"
                            }`}
                    >
                        {tab.label}
                    </button>
                ))}
            </div>

            {/* Tab Content */}
            <div>
                {activeGroup && (
                    <InspectionPointsTab
                        key={activeGroup.id}
                        group={activeGroup}
                    />
                )}

                {activeTab === "damage-list" && (
                    <div>
                        {/* Damage List content */}
                    </div>
                )}
            </div>
        </div>
    );
}