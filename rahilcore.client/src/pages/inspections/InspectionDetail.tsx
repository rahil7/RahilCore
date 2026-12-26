
import { toast } from "sonner";
import { useEffect, useRef, useState } from "react";
import { PageDetailHeader } from "../../components/layout/PageDetailHeader";
import type { InspectionDetailResponse, InspectionVehicleUpdateRequest } from "../../types/inspection";
import InspectionDetailHeader from "./details/components/InspectionDetailHeader";
import { inspectionService } from "../../services/inspection-service";
import { useNavigate, useParams } from "react-router-dom";
import InspectionCustomerSection from "./details/components/InspectionCustomerSection";
import InspectionInformationSection from "./details/components/InspectionInformationSection";
import ActivityHistorySection from "../../components/shared/ActivityHistorySection";
import InspectionVehicleSection from "./details/components/InspectionVehicleSection";
import InspectionScoringSection from "./details/components/InspectionScoringSection";
import { useAuth } from "../../contexts/useAuth";
import { InspectionStatus } from "../../config/status-config";
import InspectionVehicleEditDialog from "./scoring/dialogs/InspectionVehicleEditDialog";
import InspectionReportSection from "./details/components/InspectionReportSection";

export default function InspectionDetail() {
    const title = "Inspection Detail";
    const backTo = "/inspections";

    const { id } = useParams<{ id: string }>();
    const navigate = useNavigate();

    const { user } = useAuth();

    const [inspection, setInspection] = useState<InspectionDetailResponse | null>(null);

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);

    const [vehiclePhoto, setVehiclePhoto] = useState<{
        vehicleId: number;
        url: string | null;
    } | null>(null);

    const [vehiclePhotoRefreshKey, setVehiclePhotoRefreshKey] = useState(0);
    const [vehicleEditOpen, setVehicleEditOpen] = useState(false);

    // Prevent duplicate scoring requests
    const scoringRequestRef = useRef(false);
    const [scoringLoading, setScoringLoading] = useState(false);

    // Fetch inspection detail
    useEffect(() => {
        if (!id) return;

        const fetchDetail = async () => {
            try {
                setLoading(true);
                setError(null);

                const response = await inspectionService.getDetail(Number(id));

                console.log(response.data);

                setInspection(response.data);
            } catch (err) {
                console.error("Failed to fetch inspection detail:", err);
                setError("Failed to load inspection detail.");
            } finally {
                setLoading(false);
            }
        };

        fetchDetail();
    }, [id]);

    // Fetch vehicle photo using authenticated API
    useEffect(() => {
        const inspectionId = Number(id);
        const vehicleId = inspection?.vehicle?.vehicleId;

        if (!inspectionId || !vehicleId) return;

        let cancelled = false;
        let objectUrl: string | null = null;

        const fetchVehiclePhoto = async () => {
            try {
                setVehiclePhoto({
                    vehicleId,
                    url: null,
                });

                const blob =
                    await inspectionService.downloadVehiclePhoto(
                        inspectionId,
                        vehicleId
                    );

                if (cancelled) return;

                objectUrl = URL.createObjectURL(blob);

                setVehiclePhoto({
                    vehicleId,
                    url: objectUrl,
                });
            } catch (err) {
                if (cancelled) return;

                console.error("Failed to fetch vehicle photo:", err);

                setVehiclePhoto({
                    vehicleId,
                    url: null,
                });
            }
        };

        void fetchVehiclePhoto();

        return () => {
            cancelled = true;

            if (objectUrl) {
                URL.revokeObjectURL(objectUrl);
            }
        };
    }, [
        id,
        inspection?.vehicle?.vehicleId,
        vehiclePhotoRefreshKey,
    ]);

    // Loading state
    if (loading) {
        return (
            <div className="space-y-5">
                <PageDetailHeader title={title} backTo={backTo} />

                <p className="text-sm text-muted-foreground">
                    Loading inspection detail...
                </p>
            </div>
        );
    }

    // Error state
    if (error || !inspection) {
        return (
            <div className="space-y-5">
                <PageDetailHeader title={title} backTo={backTo} />

                <p className="text-sm text-destructive">
                    {error ?? "Inspection not found."}
                </p>
            </div>
        );
    }

    // Start / Continue / View Scoring
    const handleScoringClick = async () => {
        if (!id || scoringRequestRef.current) return;

        scoringRequestRef.current = true;
        setScoringLoading(true);

        try {
            const shouldStartScoring =
                inspection.statusId === InspectionStatus.SUBMITTED ||
                inspection.statusId === InspectionStatus.REJECTED ||
                inspection.statusId === InspectionStatus.REVISION;

            if (shouldStartScoring) {
                const response =
                    await inspectionService.startScoring(Number(id));

                if (!response.success) {
                    throw new Error(
                        response.message || "Failed to start scoring."
                    );
                }
            }

            navigate(`/inspections/${id}/scoring`);
        } catch (err) {
            console.error("Failed to open scoring:", err);

            toast.error(
                err instanceof Error
                    ? err.message
                    : "Failed to start scoring."
            );
        } finally {
            scoringRequestRef.current = false;
            setScoringLoading(false);
        }
    };

    const vehicleId = inspection.vehicle.vehicleId;

    const vehiclePhotoUrl =
        vehiclePhoto?.vehicleId === vehicleId
            ? vehiclePhoto.url
            : null;

    const vehiclePhotoLoading =
        vehiclePhoto?.vehicleId !== vehicleId;

    const handleRefreshDetail = async () => {
        if (!id) return;

        const response = await inspectionService.getDetail(Number(id));

        if (!response.success || !response.data) {
            throw new Error(response.message || "Failed to refresh inspection detail.");
        }

        setInspection(response.data);
    };

    const handleVehicleUpdate = async (
        request: InspectionVehicleUpdateRequest
    ) => {
        if (!id || !inspection) return;

        const response = await inspectionService.updateVehicle(
            Number(id),
            inspection.vehicle.vehicleId,
            request
        );

        if (!response.success) {
            throw new Error(
                response.message || "Failed to update vehicle."
            );
        }

        toast.success("Vehicle information updated successfully.");

        // Refresh vehicle photo
        setVehiclePhotoRefreshKey((prev) => prev + 1);

        // Refresh inspection detail
        try {
            const detailResponse =
                await inspectionService.getDetail(Number(id));

            if (!detailResponse.success || !detailResponse.data) {
                throw new Error(
                    detailResponse.message ||
                    "Failed to refresh inspection detail."
                );
            }

            setInspection(detailResponse.data);
        } catch (err) {
            console.error("Failed to refresh inspection detail:", err);

            toast.error(
                "Vehicle updated, but failed to refresh inspection detail."
            );
        }
    };

    return (
        <div className="w-full min-w-0 space-y-5">
            <PageDetailHeader title={title} backTo={backTo} />

            {/* Header */}
            <InspectionDetailHeader
                inspectionNo={inspection.inspectionNo}
                orderId={inspection.orderId}
                orderNo={inspection.orderNo}
                statusId={inspection.statusId}
                statusName={inspection.statusName}
                scheduleAt={inspection.scheduleAt}
                inspectorName={inspection.assignment?.inspectorName ?? null}
                createdAt={inspection.createdAt}
                createdBy={inspection.createdBy}
                lastActivityAt={inspection.lastActivityAt}
                lastActivityBy={inspection.lastActivityBy}
            />

            {/* Customer & Inspection Information */}
            <div className="grid grid-cols-1 gap-4 lg:grid-cols-2">
                <InspectionCustomerSection
                    customer={inspection.customer}
                />

                <InspectionInformationSection
                    inspectionFormName={inspection.inspectionFormName}
                    scheduleAt={inspection.scheduleAt}
                    inspectorName={inspection.assignment?.inspectorName ?? null}
                    assignedAt={inspection.assignment?.assignedAt ?? null}
                    contactPerson={inspection.picName}
                    contactPhone={inspection.picPhone}
                    submittedAt={inspection.submittedAt}
                />
            </div>

            {/* Vehicle */}
            <InspectionVehicleSection
                vehicle={inspection.vehicle}
                photoUrl={vehiclePhotoUrl}
                photoLoading={vehiclePhotoLoading}
                canEdit={inspection.statusId === InspectionStatus.UNDER_SCORING}
                onEdit={() => setVehicleEditOpen(true)}
            />

            <InspectionVehicleEditDialog
                open={vehicleEditOpen}
                onOpenChange={setVehicleEditOpen}
                vehicle={inspection.vehicle}
                photoUrl={vehiclePhotoUrl}
                onSubmit={handleVehicleUpdate}
            />

            {/* Scoring Summary */}
            <InspectionScoringSection
                statusId={inspection.statusId}
                userLevel={user?.userLevel}
                score={inspection.score}
                isLoading={scoringLoading}
                onScoringClick={handleScoringClick}
            />

            {/* Inspection Report & Certificate */}
            <InspectionReportSection
                inspectionId={inspection.inspectionId}
                sendReport={inspection.sendReport}
                report={inspection.report}
                certificate={inspection.certificate}
                onRefresh={handleRefreshDetail}
            />

            {/* Activity */}
            <ActivityHistorySection
                activities={inspection.histories ?? []}
            />
        </div>
    );
}
