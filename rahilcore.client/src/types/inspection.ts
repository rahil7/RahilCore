import type { ListQueryParams } from "./pagination";
import type {
    FilterOption,
    QueryFieldOption,
} from "./common";
import type { UserLookupDto } from "./user";
import type { Assignment, Customer, Vehicle } from "./base";
import type { FileAccess } from "./file";

export interface InspectionListItem {
    id: number;
    orderNo: string;
    inspectionNo: string;
    statusId: number;
    statusName: string;
    inspectorUsername: string;
    inspectorName: string;

    customerCode: string;
    customerName: string;
    customerType: string;

    scheduleAt: string;
    plateNo: string;
    brand: string;
    model: string;
    variant: string;

    lastActivityBy: string;
    lastActivityAt: string;
    lastActivityNote: string;
}

export interface InspectionFilterOptions {
    customerTypes: FilterOption[];
    inspectionStatus: FilterOption[];
    inspectors: UserLookupDto[];
    searchFields: QueryFieldOption[];
    sortFields: QueryFieldOption[];
}

export interface InspectionFilters {
    scheduleFrom: string,
    scheduleTo: string,
    custTypeIds: number[];
    statusIds: number[];
    inspectors: string[];
}

export interface GetInspectionsParams extends ListQueryParams {
    scheduleFrom?: string
    scheduleTo?: string
    custTypeIds?: number[];
    statusIds?: number[];
    inspectors?: string[];
}

export interface InspectionDetailResponse {
    inspectionId: number;
    inspectionNo: string;
    orderId: number;
    orderNo: string;
    statusId: number;
    statusName: string;
    picName: string | null;
    picPhone: string | null;
    inspectionFormId: number;
    inspectionFormName: string;
    scheduleAt: string;
    submittedAt: string;

    createdAt: string;
    createdBy: string;
    createdNote: string;

    lastActivityAt: string;
    lastActivityBy: string;
    lastActivityNote: string;

    customer: Customer;

    vehicle: InspectionVehicle;

    assignment: Assignment | null;

    score: InspectionScore | null;

    histories: InspectionHistory[];

    sendReport: InspectionSendReport | null;

    report: FileAccess | null;

    certificate: FileAccess | null;
}

export interface InspectionSendReport {
    isSent: boolean;
    sentAt: string;
    sentBy: string;
    recipientEmail: string;
    resendRecipientEmail: string;
}

export interface InspectionHistory {
    id: number;
    fromStatus: string | null;
    toStatus: string | null;
    actionBy: string | null;
    actionAt: string | null;
    actionNote: string | null;
}

export interface InspectionVehicle extends Vehicle {
    brandId: number | null;
    modelId: number | null;
    variantId: number | null;
    exteriorColorId: number | null;
    bodyTypeId: number | null;
    interiorColorId: number | null;
    interiorMaterialId: number | null;
    fuelTypeId: number | null;
    transmissionId: number | null;
    ownershipTypeId: number | null;
}

export interface InspectionScoringOption {
    label: string;
    value: string;
    sortNo: number;
}

export interface InspectionScoringItem {
    id: number;
    name: string;
    description: string | null;
    sortNo: number;
    inputType: string;
    options: InspectionScoringOption[];
    isRequired: boolean;
    haveNote: boolean;
    isDamaged: boolean;
    havePhoto: boolean;
    isRequiredPhoto: boolean;
    value: string | null;
    note: string | null;
    photos: InspectionScoringPhoto[] | null;
    resultId: number | null;
}

export interface InspectionScoringPhoto {
    id: number;
    fileName: string;
    contentType: string | null;
    fileSize: number;
}

export interface InspectionScoringSubsection {
    id: number;
    name: string;
    description: string | null;
    sortNo: number;
    items: InspectionScoringItem[];
}


export interface InspectionScoringSection {
    id: number;
    name: string;
    description: string | null;
    sortNo: number;
    subsections: InspectionScoringSubsection[];
}

export interface InspectionScoringGroup {
    id: number;
    name: string;
    description: string | null;
    sortNo: number;
    sections: InspectionScoringSection[];
}

export interface InspectionScoringVehicle {
    vehicleId: number;
    plateNo: string | null;
    brand: string | null;
    model: string | null;
    variant: string | null;
    yearOfManufacture: number | null;
    exteriorColor: string | null;
    bodyType: string | null;
    interiorColor: string | null;
    interiorMaterial: string | null;
    vin: string | null;
    engineNo: string | null;
    taxExpiryDate: string | null;
    odometer: number | null;
    fuelType: string | null;
    transmission: string | null;
    engineCapacity: string | number | null;
    ownershipType: string | null;
    firstOwnership: boolean | null;
}

export interface InspectionScoringResponse {
    inspectionId: number;
    inspectionNo: string;
    orderId: number;
    orderNo: string;
    statusId: number;
    statusName: string;
    isOptimal: boolean;
    isTestDrive: boolean;
    isRepaint: boolean;
    inspectionNote: string | null;
    currentScore: number | null;
    currentGrade: string | null;
    interiorGrade: string | null;
    exteriorGrade: string | null;
    engineGrade: string | null;
    scoredAt: string | null;
    scoredBy: string | null;
    scoredNote: string | null;
    approvedAt: string | null;
    approvedBy: string | null;
    approvalNote: string | null;
    vehicle: InspectionScoringVehicle;
    reportNote: string;
    isMajorAccidentFree: boolean;
    isFloodFree: boolean;
    rptHasGenerate: boolean;
    canRevision: boolean;
}

export interface InspectionScore {
    currentGrade: string | null;
    scoredAt: string | null;
    scoredBy: string | null;
    scoredNote: string | null;
    approvedAt: string | null;
    approvedBy: string | null;
    approvalNote: string | null;
}

export interface InspectionScoringResult {
    inspectionGroup: InspectionScoringGroup[];
}

export interface InspectionScoringDamage {
    id: number;
    inspectionId: number;
    formItemId: number;
    formItemName: string | null;
    sourceType: string;
    damageAreaId: number | null;
    damageAreaName: string | null;
    noteId: number;
    noteName: string | null;
    note: string | null;
    photos: FileAccess[] | null;
    isActive: boolean;
}

export interface InspectionSubmitScoringRequest {
    grade: string;
    interiorGrade: string;
    exteriorGrade: string;
    engineGrade: string;
    reportNote: string;
    isMajorAccidentFree: boolean;
    isFloodFree: boolean;
    note: string;
}

export interface InspectionApprovalScoringRequest {
    note: string;
}

export interface InspectionResultInformationRequest {
    isOptimal: boolean;
    isTestDrive: boolean;
    isRepaint: boolean;
    inspectionNote: string;
}

export interface InspectionReportGeneratResponse {
    inspectionId: number;
    inspectionNo: string;
    generatedAt: string | null;
    documents: PreviewDocument[];
}

export interface PreviewDocument {
    type: "REPORT" | "CERTIFICATE";
    fileName: string;
    fileSize: number;
    previewUrl: string;
    downloadUrl: string;
}

export interface InspectionItemUpdateRequest {
    value: string,
    note: string | null;
}

export interface InspectionTierOptions {
    velgTypes: FilterOption[];
    tierBrands: FilterOption[];
}

export interface InspectionTireRequest {
    items: InspectionTireItemRequest[];
}

export interface InspectionTireItemRequest {
    resultId: number;
    request: InspectionItemUpdateRequest;
}

export interface InspectionPhotoUpdateRequest {
    file: File;
    note: string;
}

export interface DamageOptions {
    damageAreas: FilterOption[];
    damageNotes: DamageNote[];
}

export interface DamageNote {
    id: number;
    name: string;
    sizeCode: string;
    description: string | null;
}

export interface DamageAddRequest {
    damageAreaId: number;
    formItemId: number;
    damageNoteId: number;
    note: string;
    file: File;
}

export interface DamageUpdateRequest {
    formItemId: number;
    damageNoteId: number;
    note: string;
    file?: File;
    isActive: boolean;
}

export interface InspectionVehicleOptions {
    colors: FilterOption[];
    brands: FilterOption[];
    bodyTypes: FilterOption[];
    materials: FilterOption[];
    fuelTypes: FilterOption[];
    transmissions: FilterOption[];
    ownershipTypes: FilterOption[];
}

export interface InspectionVehicleUpdateRequest {
    plateNo: string | null;
    yearOfManufacture: number | null;
    vin: string | null;
    engineNo: string | null;
    taxExpiryDate: string | null;
    odometer: number | null;
    engineCapacity: number | null;
    firstOwnership: boolean | null;
    brandId: number | null;
    modelId: number | null;
    variantId: number | null;
    exteriorColorId: number | null;
    bodyTypeId: number | null;
    interiorColorId: number | null;
    interiorMaterialId: number | null;
    fuelTypeId: number | null;
    transmissionId: number | null;
    ownershipTypeId: number | null;
    photo: File | null;
    note: string;
}