import { apiClient, type ApiResponse } from "../lib/api-client";
import type { FilterOption } from "../types/common";
import type { FileAccess } from "../types/file";
import type {
    DamageAddRequest,
    DamageOptions,
    DamageUpdateRequest,
    GetInspectionsParams,
    InspectionApprovalScoringRequest,
    InspectionDetailResponse,
    InspectionFilterOptions,
    InspectionItemUpdateRequest,
    InspectionListItem,
    InspectionPhotoUpdateRequest,
    InspectionReportGeneratResponse,
    InspectionScoringDamage,
    InspectionScoringResponse,
    InspectionScoringResult,
    InspectionSubmitScoringRequest,
    InspectionTierOptions,
    InspectionTireRequest,
    InspectionVehicleOptions,
    InspectionVehicleUpdateRequest
} from "../types/inspection";
import type { PagedResponse } from "../types/pagination";

function buildQueryString(params: GetInspectionsParams): string {
    const query = new URLSearchParams();

    if (params.page != null) {
        query.set("page", String(params.page));
    }

    if (params.pageSize != null) {
        query.set("pageSize", String(params.pageSize));
    }

    if (params.searchBy) {
        query.set("searchBy", params.searchBy);
    }

    if (params.searchKey?.trim()) {
        query.set("searchKey", params.searchKey.trim());
    }

    if (params.sortBy) {
        query.set("sortBy", params.sortBy);
    }

    if (params.sortDirection) {
        query.set("sortDirection", params.sortDirection);
    }

    if (params.scheduleFrom) {
        query.set("scheduleFrom", params.scheduleFrom);
    }

    if (params.scheduleTo) {
        query.set("scheduleTo", params.scheduleTo);
    }

    params.custTypeIds?.forEach((id) => {
        query.append("custTypeIds", String(id));
    });

    params.statusIds?.forEach((id) => {
        query.append("statusIds", String(id));
    });

    params.inspectors?.forEach((username) => {
        query.append("inspectors", username);
    });

    return query.toString();
}

export const inspectionService = {
    getFilterOptions() {
        return apiClient.get<ApiResponse<InspectionFilterOptions>>(
            "/api/inspections/filter-options",
        );
    },

    getTierOptions() {
        return apiClient.get<ApiResponse<InspectionTierOptions>>(
            "/api/inspections/tire-options",
        );
    },

    getVehicleOptions() {
        return apiClient.get<ApiResponse<InspectionVehicleOptions>>(
            "/api/inspections/vehicle-options",
        );
    },

    getDamageOptions() {
        return apiClient.get<ApiResponse<DamageOptions>>(
            "/api/inspections/damage-options",
        );
    },

    getDamageAreaItems(id: number, areaId: number) {
        return apiClient.get<ApiResponse<FilterOption[]>>(
            `/api/inspections/${id}/damage/area/${areaId}/items`,
        );
    },

    getList(params: GetInspectionsParams = {}) {
        const query = buildQueryString(params);
        const url = query
            ? `/api/inspections?${query}`
            : "/api/inspections";

        return apiClient.get<PagedResponse<InspectionListItem>>(url);
    },

    getDetail(id: number) {
        return apiClient.get<ApiResponse<InspectionDetailResponse>>(
            `/api/inspections/${id}`,
        );
    },

    getScoring(id: number) {
        return apiClient.get<ApiResponse<InspectionScoringResponse>>(
            `/api/inspections/${id}/scoring`,
        );
    },

    getScoringResults(id: number) {
        return apiClient.get<ApiResponse<InspectionScoringResult>>(
            `/api/inspections/${id}/scoring/results`,
        );
    },

    getScoringDamages(id: number) {
        return apiClient.get<ApiResponse<InspectionScoringDamage[]>>(
            `/api/inspections/${id}/scoring/damages`,
        );
    },

    getVehicleImage: async (vehicleId: number) => {
        return await apiClient.get<ApiResponse<FileAccess>>(
            `/api/inspections/${vehicleId}/image`
        );
    },

    getScoringPhotos(id: number, resultId: number) {
        return apiClient.get<ApiResponse<FileAccess[]>>(
            `/api/inspections/${id}/scoring/items/${resultId}/photos`
        );
    },

    startScoring(id: number) {
        return apiClient.put<ApiResponse<void>>(
            `/api/inspections/${id}/scoring/start`,
            null,
        );
    },

    submitScoring(
        id: number,
        data: InspectionSubmitScoringRequest
    ) {
        return apiClient.put<ApiResponse<void>>(
            `/api/inspections/${id}/scoring/submit`,
            data,
        );
    },

    approvalScoring(
        id: number,
        data: InspectionApprovalScoringRequest
    ) {
        return apiClient.put<ApiResponse<void>>(
            `/api/inspections/${id}/scoring/approval`,
            data,
        );
    },

    rejectScoring(
        id: number,
        data: InspectionApprovalScoringRequest
    ) {
        return apiClient.put<ApiResponse<void>>(
            `/api/inspections/${id}/scoring/reject`,
            data,
        );
    },

    revisionScoring(
        id: number,
        data: InspectionApprovalScoringRequest
    ) {
        return apiClient.put<ApiResponse<void>>(
            `/api/inspections/${id}/scoring/revision`,
            data,
        );
    },


    previewReport(id: number) {
        return apiClient.post<ApiResponse<InspectionReportGeneratResponse>>(
            `/api/inspections/${id}/report/generate`,
            null,
        );
    },

    updateItem(
        id: number,
        itemId: number,
        payload: InspectionItemUpdateRequest
    ) {
        return apiClient.put<ApiResponse<void>>(
            `/api/inspections/${id}/items/${itemId}`,
            payload
        );
    },

    tireUpdate(
        id: number,
        payload: InspectionTireRequest
    ) {
        return apiClient.put<ApiResponse<void>>(
            `/api/inspections/${id}/tires`,
            payload
        );
    },

    updateItemPhoto(
        id: number,
        itemId: number,
        data: InspectionPhotoUpdateRequest
    ) {
        const formData = new FormData();

        formData.append("file", data.file);
        formData.append("note", data.note);

        return apiClient.put<ApiResponse<void>>(
            `/api/inspections/${id}/items/${itemId}/photo`,
            formData
        );
    },

    downloadItemPhoto(id: number, itemId: number) {
        return apiClient.getBlob(
            `/api/inspections/${id}/items/${itemId}/photo/download`
        );
    },

    downloadDamagePhoto(id: number, damageId: number) {
        return apiClient.getBlob(
            `/api/inspections/${id}/damages/${damageId}/photo/download`
        );
    },

    createDamage(id: number, data: DamageAddRequest) {
        const formData = new FormData();

        formData.append("damageAreaId", String(data.damageAreaId));
        formData.append("formItemId", String(data.formItemId));
        formData.append("damageNoteId", String(data.damageNoteId));
        formData.append("note", data.note);
        formData.append("file", data.file);

        return apiClient.post<ApiResponse<void>>(
            `/api/inspections/${id}/damages`,
            formData
        );
    },

    updateDamage(
        id: number,
        damageId: number,
        data: DamageUpdateRequest
    ) {
        const formData = new FormData();

        formData.append("formItemId", String(data.formItemId));
        formData.append("damageNoteId", String(data.damageNoteId));
        formData.append("note", data.note);
        formData.append("isActive", String(data.isActive));

        if (data.file) {
            formData.append("file", data.file);
        }

        return apiClient.patch<ApiResponse<void>>(
            `/api/inspections/${id}/damages/${damageId}`,
            formData
        );
    },

    downloadVehiclePhoto(id: number, vehicleId: number) {
        return apiClient.getBlob(
            `/api/inspections/${id}/vehicle/${vehicleId}/photo/download`
        );
    },

    updateVehicle(
        id: number,
        vehicleId: number,
        data: InspectionVehicleUpdateRequest
    ) {
        const formData = new FormData();

        const append = (
            key: string,
            value: string | number | boolean | null
        ) => {
            if (value !== null) {
                formData.append(key, String(value));
            }
        };

        append("plateNo", data.plateNo);
        append("yearOfManufacture", data.yearOfManufacture);
        append("vin", data.vin);
        append("engineNo", data.engineNo);
        append("taxExpiryDate", data.taxExpiryDate);
        append("odometer", data.odometer);
        append("engineCapacity", data.engineCapacity);
        append("firstOwnership", data.firstOwnership);
        append("brandId", data.brandId);
        append("modelId", data.modelId);
        append("variantId", data.variantId);
        append("exteriorColorId", data.exteriorColorId);
        append("bodyTypeId", data.bodyTypeId);
        append("interiorColorId", data.interiorColorId);
        append("interiorMaterialId", data.interiorMaterialId);
        append("fuelTypeId", data.fuelTypeId);
        append("transmissionId", data.transmissionId);
        append("ownershipTypeId", data.ownershipTypeId);

        if (data.photo) {
            formData.append("photo", data.photo);
        }

        formData.append("note", data.note);

        return apiClient.patch<ApiResponse<void>>(
            `/api/inspections/${id}/vehicle/${vehicleId}`,
            formData
        );
    },

    sendReport(id: number) {
        return apiClient.post<ApiResponse<void>>(
            `/api/inspections/${id}/send-report`,
            null
        );
    },

    downloadReport(id: number) {
        return apiClient.getBlob(
            `/api/inspections/${id}/report/download`
        );
    },

    downloadCertificate(id: number) {
        return apiClient.getBlob(
            `/api/inspections/${id}/certificate/download`
        );
    },

}