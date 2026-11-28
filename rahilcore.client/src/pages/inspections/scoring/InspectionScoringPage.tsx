import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { inspectionService } from "../../../services/inspection-service";
import { PageDetailHeader } from "../../../components/layout/PageDetailHeader";
import type { InspectionScoringResponse } from "../../../types/inspection";
import InspectionScoringHeader from "./components/InspectionScoringHeader";
import InspectionScoringInformation from "./components/InspectionScoringInformation";
import InspectionScoringWorkspace from "./components/InspectionScoringWorkspace";

export default function InspectionScoringPage() {
    const { id } = useParams<{ id: string }>();
    const title: string = "Inspection Scoring";
    const backTo: string = `/inspections/${id}`;
    const [scoring, setScoring] = useState<InspectionScoringResponse | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    useEffect(() => {
        if (!id) return;

        const fetchScoring = async () => {
            try {
                setLoading(true);
                setError(null);

                const response = await inspectionService.getScoring(Number(id));

                if (!response.success || !response.data) {
                    throw new Error(response.message || "Failed to load inspection scoring.");
                }

                setScoring(response.data);

            } catch (err) {
                console.error("Failed to fetch inspection scoring:", err);
                setError(err instanceof Error ? err.message : "Failed to load inspection scoring.");
            } finally {
                setLoading(false);
            }
        };

        fetchScoring();
    }, [id]);

    if (loading) {
        return (
            <div className="space-y-5">
                <PageDetailHeader title={title} backTo={backTo} />
                <p className="text-sm text-muted-foreground">Loading order detail...</p>
            </div>
        );
    }

    if (error || !scoring) {
        return (
            <div className="space-y-5">
                <PageDetailHeader title={title} backTo={backTo} />
                <p className="text-sm text-destructive">
                    {error ?? "Inspection not found."}
                </p>
            </div>
        );
    }

    return (
        <div className="w-full min-w-0 space-y-5">
            <PageDetailHeader title={title} backTo={backTo} />

            {/* Inspection & Vehicle Information */}
            <InspectionScoringHeader scoring={scoring} />

            {/* Scoring Information */}
            <InspectionScoringInformation scoring={scoring} />

            {/* Scoring Workspace */}
            <InspectionScoringWorkspace scoring={scoring} />
        </div>
    );
}