
import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";

import { inspectionService } from "../../../services/inspection-service";
import { PageDetailHeader } from "../../../components/layout/PageDetailHeader";
import type { InspectionScoringResponse } from "../../../types/inspection";

import InspectionScoringHeader from "./components/InspectionScoringHeader";
import InspectionScoringInformation from "./components/InspectionScoringInformation";
import InspectionScoringWorkspace from "./components/InspectionScoringWorkspace";
import InspectionOverallAssessment from "./components/InspectionOverallAssessment";

export default function InspectionScoringPage() {
    const { id } = useParams<{ id: string }>();

    const title: string = "Inspection Scoring";
    const backTo: string = `/inspections/${id}`;

    const [scoring, setScoring] = useState<InspectionScoringResponse | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const [vehiclePhoto, setVehiclePhoto] = useState<{
        vehicleId: number;
        url: string | null;
    } | null>(null);

    const [vehiclePhotoLoading, setVehiclePhotoLoading] = useState(false);

    // Fetch Scoring Detail
    useEffect(() => {
        if (!id) return;

        let cancelled = false;

        const fetchScoring = async () => {
            try {
                setLoading(true);
                setError(null);

                const response = await inspectionService.getScoring(Number(id));

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message || "Failed to load inspection scoring."
                    );
                }

                if (!cancelled) {
                    setScoring(response.data);
                }
            } catch (err) {
                if (cancelled) return;

                console.error("Failed to fetch inspection scoring:", err);

                setError(
                    err instanceof Error
                        ? err.message
                        : "Failed to load inspection scoring."
                );
            } finally {
                if (!cancelled) {
                    setLoading(false);
                }
            }
        };

        fetchScoring();

        return () => {
            cancelled = true;
        };
    }, [id]);

    // Fetch Vehicle Photo
    useEffect(() => {
        const vehicleId = scoring?.vehicle?.vehicleId;

        if (!vehicleId) return;

        let cancelled = false;

        const fetchVehicleImage = async () => {
            try {
                setVehiclePhotoLoading(true);

                const response = await inspectionService.getVehicleImage(vehicleId);

                if (cancelled) return;

                setVehiclePhoto({
                    vehicleId,
                    url: response.data?.url ?? null,
                });
            } catch (err) {
                if (cancelled) return;

                console.error("Failed to fetch vehicle image:", err);

                setVehiclePhoto({
                    vehicleId,
                    url: null,
                });
            } finally {
                if (!cancelled) {
                    setVehiclePhotoLoading(false);
                }
            }
        };

        fetchVehicleImage();

        return () => {
            cancelled = true;
        };
    }, [scoring?.vehicle?.vehicleId]);

    if (loading) {
        return (
            <div className="space-y-5">
                <PageDetailHeader title={title} backTo={backTo} />
                <p className="text-sm text-muted-foreground">
                    Loading inspection scoring...
                </p>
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

    const vehicleId = scoring.vehicle.vehicleId;

    const vehiclePhotoUrl =
        vehiclePhoto?.vehicleId === vehicleId
            ? vehiclePhoto.url
            : null;

    const isVehiclePhotoLoading =
        vehiclePhotoLoading ||
        vehiclePhoto?.vehicleId !== vehicleId;

    return (
        <div className="w-full min-w-0 space-y-5">
            <PageDetailHeader title={title} backTo={backTo} />

            {/* Inspection & Vehicle Information */}
            <InspectionScoringHeader
                scoring={scoring}
                photoUrl={vehiclePhotoUrl}
                photoLoading={isVehiclePhotoLoading}
            />

            {/* Scoring Information */}
            <InspectionScoringInformation scoring={scoring} />

            <InspectionOverallAssessment
                scoring={scoring}
                onSubmit={async (request) => {
                    console.log("Overall Assessment:", request);
                }}
            />

            {/* Scoring Workspace */}
            <InspectionScoringWorkspace scoring={scoring} />
        </div>
    );
}
