import { toast } from "sonner";
import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";

import { inspectionService } from "../../../services/inspection-service";
import { PageDetailHeader } from "../../../components/layout/PageDetailHeader";

import type {
    InspectionScoringResponse,
    InspectionScoringResult,
    PreviewDocument,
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
import { Dialog, DialogContent } from "../../../components/ui/dialog";
import { FileSearch, LoaderCircle } from "lucide-react";
import { Button } from "../../../components/ui/button";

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

    const [previewLoading, setPreviewLoading] = useState(false);
    const [previewDocuments, setPreviewDocuments] = useState<PreviewDocument[]>([]);
    const [previewDialogOpen, setPreviewDialogOpen] = useState(false);

    const handlePreviewReport = async () => {
        if (!id || previewLoading) return;

        setPreviewLoading(true);
        setPreviewDialogOpen(false);

        try {
            const response = await inspectionService.previewReport(Number(id));

            if (!response.success || !response.data) {
                throw new Error(
                    response.message || "Failed to generate report preview."
                );
            }

            if (!response.data.documents?.length) {
                throw new Error("Preview berhasil diproses, tetapi dokumen tidak ditemukan.");
            }

            setPreviewDocuments(response.data.documents);

            // Refresh flag RptHasGenerate dari backend.
            // Jika refresh gagal, dokumen yang sudah berhasil dibuat tetap bisa dibuka.
            try {
                const scoringResponse =
                    await inspectionService.getScoring(Number(id));

                if (scoringResponse.success && scoringResponse.data) {
                    setScoring(scoringResponse.data);
                }
            } catch (refreshError) {
                console.error("Failed to refresh scoring after preview:", refreshError);
            }

            setPreviewDialogOpen(true);
        } catch (err) {
            console.error("Failed to generate report preview:", err);

            toast.error(
                err instanceof Error
                    ? err.message
                    : "Failed to generate report preview."
            );
        } finally {
            setPreviewLoading(false);
        }
    };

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

    const reportGenerated = scoring.rptHasGenerate;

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
            {(scoring.statusId !== InspectionStatus.APPROVED || scoring.canRevision) && (
                <InspectionOverallAssessment
                    key={JSON.stringify(scoring)}
                    scoring={scoring}
                    mode={mode}
                    reportGenerated={reportGenerated}
                    previewLoading={previewLoading}
                    onPreviewReport={handlePreviewReport}
                    onSubmit={async (request) => {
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

                        navigate(backTo);
                    }}

                    onRevision={async (note) => {
                        const response = await inspectionService.revisionScoring(
                            Number(id),
                            { note }
                        );

                        if (!response.success) {
                            throw new Error(
                                response.message || "Failed to request scoring revision."
                            );
                        }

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

            {/* Loading Dialog: stays open while the preview endpoint is running. */}
            <Dialog
                open={previewLoading}
                onOpenChange={() => undefined}
            >
                <DialogContent
                    className="sm:max-w-sm"
                    showCloseButton={false}
                >
                    <div className="flex flex-col items-center gap-4 py-5 text-center">
                        <LoaderCircle className="h-10 w-10 animate-spin text-primary" />

                        <div className="space-y-1">
                            <h3 className="font-semibold">
                                Generating Preview
                            </h3>

                            <p className="text-sm text-muted-foreground">
                                Please wait while we generate the inspection documents.
                            </p>
                        </div>
                    </div>
                </DialogContent>
            </Dialog>

            {/* Generated Documents Dialog */}
            <Dialog
                open={previewDialogOpen}
                onOpenChange={setPreviewDialogOpen}
            >
                <DialogContent className="sm:max-w-lg">
                    <div className="space-y-1">
                        <h3 className="text-lg font-semibold">
                            Preview Documents
                        </h3>
                        <p className="text-sm text-muted-foreground">
                            Dokumen berhasil dibuat. Silakan periksa sebelum melakukan approval.
                        </p>
                    </div>

                    <div className="space-y-3">
                        {previewDocuments.map((document) => (
                            <div
                                key={document.type}
                                className="flex items-center justify-between gap-3 rounded-lg border p-3"
                            >
                                <div className="min-w-0">
                                    <p className="text-sm font-medium">
                                        {document.type === "REPORT"
                                            ? "Inspection Report"
                                            : "Inspection Certificate"}
                                    </p>
                                    <p className="truncate text-xs text-muted-foreground">
                                        {document.fileName}
                                    </p>
                                    <p className="text-xs text-muted-foreground">
                                        {(document.fileSize / 1024 / 1024).toFixed(2)} MB
                                    </p>
                                </div>

                                <Button
                                    size="sm"
                                    variant="outline"
                                    onClick={() =>
                                        window.open(
                                            document.previewUrl,
                                            "_blank",
                                            "noopener,noreferrer"
                                        )
                                    }
                                >
                                    <FileSearch className="mr-2 h-4 w-4" />
                                    Open
                                </Button>
                            </div>
                        ))}
                    </div>
                </DialogContent>
            </Dialog>
        </div>
    );
}
