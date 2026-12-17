import { toast } from "sonner";
import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";

import { inspectionService } from "../../../services/inspection-service";
import { PageDetailHeader } from "../../../components/layout/PageDetailHeader";

import type {
    InspectionScoringResponse,
    InspectionScoringResult,
} from "../../../types/inspection";

import { useAuth } from "../../../contexts/useAuth";
import {
    isInspectorScorer,
    canApproveScoring,
} from "../../../contexts/auth-permissions";

import { InspectionStatus } from "../../../config/status-config";

import InspectionScoringHeader from "./components/InspectionScoringHeader";
import InspectionScoringInformation from "./components/InspectionScoringInformation";
import InspectionScoringWorkspace from "./components/InspectionScoringWorkspace";
import InspectionOverallAssessment, {
    type ScoringMode,
} from "./components/InspectionOverallAssessment";
import InspectionResultInformation from "./components/InspectionResultInformation";

export default function InspectionScoringPage() {
    const navigate = useNavigate();
    const { id } = useParams<{ id: string }>();
    const { user } = useAuth();

    const title = "Inspection Scoring";
    const backTo = `/inspections/${id}`;

    const [scoring, setScoring] =
        useState<InspectionScoringResponse | null>(null);

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    // Scoring Results / Workspace
    const [scoringResults, setScoringResults] =
        useState<InspectionScoringResult | null>(null);

    const [resultsLoading, setResultsLoading] = useState(false);
    const [resultsError, setResultsError] = useState<string | null>(null);

    // Vehicle Photo
    const [vehiclePhoto, setVehiclePhoto] = useState<{
        vehicleId: number;
        url: string | null;
    } | null>(null);

    const [vehiclePhotoLoading, setVehiclePhotoLoading] = useState(false);

    // User Permission
    const canScore = isInspectorScorer(user?.userLevel);
    const canApprove = canApproveScoring(user?.userLevel);

    // Fetch Scoring Detail
    useEffect(() => {
        if (!id) return;

        let cancelled = false;

        const fetchScoring = async () => {
            try {
                setLoading(true);
                setError(null);

                const response = await inspectionService.getScoring(
                    Number(id)
                );

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message ||
                        "Failed to load inspection scoring."
                    );
                }

                console.log(response);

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

        void fetchScoring();

        return () => {
            cancelled = true;
        };
    }, [id]);

    // Fetch Scoring Results - Initial Load
    useEffect(() => {
        if (!scoring || !id) return;

        let cancelled = false;

        const fetchResults = async () => {
            try {
                setResultsLoading(true);

                const response =
                    await inspectionService.getScoringResults(Number(id));

                if (!response.success || !response.data) {
                    throw new Error(
                        response.message ||
                        "Failed to load inspection scoring results."
                    );
                }

                if (!cancelled) {
                    setScoringResults(response.data);
                    setResultsError(null);
                }
            } catch (err) {
                if (cancelled) return;

                console.error("Failed to fetch scoring results:", err);

                setResultsError(
                    err instanceof Error
                        ? err.message
                        : "Failed to load inspection scoring results."
                );
            } finally {
                if (!cancelled) {
                    setResultsLoading(false);
                }
            }
        };

        void fetchResults();

        return () => {
            cancelled = true;
        };
    }, [id, scoring]);

    // Fetch Vehicle Photo
    useEffect(() => {
        const vehicleId = scoring?.vehicle?.vehicleId;

        if (!vehicleId) return;

        let cancelled = false;

        const fetchVehicleImage = async () => {
            try {
                setVehiclePhotoLoading(true);

                const response =
                    await inspectionService.getVehicleImage(vehicleId);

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

        void fetchVehicleImage();

        return () => {
            cancelled = true;
        };
    }, [scoring?.vehicle?.vehicleId]);

    // Refresh Scoring Results
    const handleRefreshResults = async () => {
        if (!id || resultsLoading) return;

        try {
            setResultsLoading(true);
            setResultsError(null);

            const response =
                await inspectionService.getScoringResults(Number(id));

            if (!response.success || !response.data) {
                throw new Error(
                    response.message ||
                    "Failed to refresh inspection scoring results."
                );
            }

            setScoringResults(response.data);
        } catch (err) {
            console.error("Failed to refresh scoring results:", err);

            setResultsError(
                err instanceof Error
                    ? err.message
                    : "Failed to refresh inspection scoring results."
            );
        } finally {
            setResultsLoading(false);
        }
    };

    // Determine Scoring Mode
    const getScoringMode = (): ScoringMode | null => {
        if (!scoring) return null;

        switch (scoring.statusId) {
            case InspectionStatus.SUBMITTED:
            case InspectionStatus.REJECTED:
            case InspectionStatus.UNDER_SCORING:
                return canScore ? "SCORING" : null;

            case InspectionStatus.AWAITING_APPROVAL:
                if (canApprove) return "APPROVAL";

                if (user?.userLevel === "SA") return "VIEW";

                return null;

            case InspectionStatus.APPROVED:
                return canScore ? "VIEW" : null;

            default:
                return null;
        }
    };

    const mode = getScoringMode();

    // Loading State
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

    // Error State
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

    // Access Denied
    if (!mode) {
        return (
            <div className="space-y-5">
                <PageDetailHeader title={title} backTo={backTo} />

                <p className="text-sm text-muted-foreground">
                    You do not have permission to access this scoring.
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

            {/* Inspection Result Information */}
            <InspectionResultInformation
                scoring={scoring}
                editable={mode === "SCORING"}
                onSave={async (request) => {
                    // TODO: Connect update inspection result API
                    console.log("Inspection Result Information:", request);
                }}
            />

            {/* Overall Assessment */}
            {scoring.statusId !== InspectionStatus.APPROVED && (
                <InspectionOverallAssessment
                    scoring={scoring}
                    mode={mode}
                    onSubmit={async (request) => {
                        try {
                            const response = await inspectionService.submitScoring(
                                Number(id),
                                {
                                    grade: request.grade,
                                    engineGrade: request.engineGrade,
                                    interiorGrade: request.interiorGrade,
                                    exteriorGrade: request.exteriorGrade,
                                    note: request.note,
                                    reportNote: request.reportNote,
                                    isMajorAccidentFree: request.isMajorAccidentFree,
                                    isFloodFree: request.isFloodFree,
                                }
                            );

                            if (!response.success) {
                                throw new Error(
                                    response.message || "Failed to submit scoring."
                                );
                            }

                            toast.success(
                                response.message || "Scoring submitted successfully."
                            );

                            const scoringResponse = await inspectionService.getScoring(
                                Number(id)
                            );

                            if (!scoringResponse.success || !scoringResponse.data) {
                                throw new Error(
                                    scoringResponse.message ||
                                    "Failed to refresh scoring information."
                                );
                            }

                            setScoring(scoringResponse.data);
                        } catch (err) {
                            console.error("Failed to submit scoring:", err);

                            toast.error(
                                err instanceof Error
                                    ? err.message
                                    : "Failed to submit scoring."
                            );
                        }
                    }}

                    onApprove={async (note) => {
                        const response = await inspectionService.approvalScoring(
                            Number(id),
                            { note }
                        );

                        if (!response.success) {
                            throw new Error(
                                response.message || "Failed to approve scoring."
                            );
                        }

                        toast.success(
                            response.message || "Scoring approved successfully."
                        );

                        const scoringResponse = await inspectionService.getScoring(
                            Number(id)
                        );

                        if (!scoringResponse.success || !scoringResponse.data) {
                            throw new Error(
                                scoringResponse.message ||
                                "Failed to refresh scoring information."
                            );
                        }

                        setScoring(scoringResponse.data);
                    }}

                    onReject={async (note) => {
                        const response = await inspectionService.rejectScoring(
                            Number(id),
                            { note }
                        );

                        if (!response.success) {
                            throw new Error(
                                response.message || "Failed to request rejection."
                            );
                        }

                        toast.success(
                            response.message || "Scoring rejection requested successfully."
                        );

                        navigate(backTo);
                    }}

                />
            )}

            {/* Scoring Workspace */}
            <InspectionScoringWorkspace
                inspectionId={Number(id)}
                scoringResults={scoringResults}
                loading={resultsLoading}
                error={resultsError}
                onRefresh={handleRefreshResults}
                readOnly={mode !== "SCORING"}
            />
        </div>
    );
}
