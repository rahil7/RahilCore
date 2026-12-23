using RahilCore.Application.Abstractions.Persistence;
using RahilCore.Application.Abstractions.Storage;
using RahilCore.Application.Common.Exceptions;
using RahilCore.Application.Common.Helpers;
using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Inspections.Reports;
using RahilCore.Application.Features.MasterParameters;
using Scriban;

namespace RahilCore.Infrastructure.Reports.Inspection
{
    public sealed class InspectionReportService(
        IHtmlPdfRenderer pdfRenderer,
        IInspectionRepository inspectionRepo,
        IMasterParameterRepository masterParameterRepo,
        IObjectStorageService objectStorageService,
        IUnitOfWork uow
        ) : IInspectionReportService
    {
        private readonly string templateDirectory = Path.Combine(
            AppContext.BaseDirectory,
            "Reports",
            "Inspection",
            "Templates");

        private readonly string stylesDirectory = Path.Combine(
            AppContext.BaseDirectory,
            "Reports",
            "Inspection",
            "Templates",
            "Styles");

        private readonly string assetsDirectory = Path.Combine(AppContext.BaseDirectory, "Reports", "Inspection", "Assets");

        private async Task<string?> GetOptimizedImageFileAsync(string? storageKey, string tempDirectory, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(storageKey))
                return null;

            var imageBytes = await objectStorageService.DownloadAsync(
                storageKey,
                ct);

            using var stream = new MemoryStream(imageBytes);

            var optimizedBytes = ImageWebpConverter.ConvertForPdf(stream);

            if (optimizedBytes.Length == 0)
                throw new InvalidOperationException(
                    $"Failed to optimize image: {storageKey}");

            var filePath = Path.Combine(tempDirectory,$"{Guid.NewGuid():N}.jpg");

            await File.WriteAllBytesAsync(filePath, optimizedBytes, ct);

            return filePath;
        }

        private static async Task<string> RenderFileAsync(string path, object model, CancellationToken ct)
        {
            var source = await File.ReadAllTextAsync(path, ct);

            var template = Template.Parse(source);

            if (template.HasErrors)
            {
                var errors = string.Join(
                    Environment.NewLine,
                    template.Messages.Select(x => x.Message));

                throw new InvalidOperationException($"Template parsing failed: {path}{Environment.NewLine}{errors}");
            }

            return template.Render(model);
        }

        private async Task<string> GetImageDataUriAsync(string fileName, CancellationToken ct)
        {
            var path = Path.Combine(assetsDirectory, fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException(
                    $"Report asset not found: {path}");

            var bytes = await File.ReadAllBytesAsync(path, ct);

            return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
        }

        public async Task<byte[]> GenerateReportInspectionAsync(long inspectionId, CancellationToken ct = default)
        {
            var insp = await inspectionRepo.GetInspectionReport(inspectionId, ct);

            if (insp is null)
            {
                throw new InvalidOperationException("Inspection Not Found");
            }

            var tempDirectory = Path.Combine(Path.GetTempPath(), "RahilCore", "InspectionReports", Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(tempDirectory);

            try
            {
                var formId = insp.OrderItem!.InspectionFormId;
                var showTires = formId == 2;
                var showTestDrive = formId == 2;
                var showEngine = formId == 2;

                var scoreInfo = await masterParameterRepo.GetByIdAsync(105, MasterParameterTypes.INSPECTION_INFO_SCORE, ct);
                var disclaimer = await masterParameterRepo.GetByIdAsync(104, MasterParameterTypes.INSPECTION_DISCLAIMER, ct);

                var vehicle = insp.OrderItem?.Vehicle;

                var mainPhotoPath = await GetOptimizedImageFileAsync(vehicle?.StorageKey, tempDirectory, ct);

                var score = new InspectionReportScoreDto
                {
                    EngineGrade = insp.EngineGrade,
                    ExteriorGrade = insp.ExteriorGrade,
                    InteriorGrade = insp.InteriorGrade,
                    OverallGrade = insp.CurrentGrade
                };

                var vehicleDto = new InspectionReportVehicleDto
                {
                    PlateNo = insp.OrderItem?.Vehicle?.PlateNo,
                    Brand = insp.OrderItem?.Vehicle?.Brand?.Name,
                    Model = insp.OrderItem?.Vehicle?.Model?.Name,
                    Variant = insp.OrderItem?.Vehicle?.Variant?.Name,
                    ExteriorColor = insp.OrderItem?.Vehicle?.ExteriorColor?.Name,
                    InteriorColor = insp.OrderItem?.Vehicle?.InteriorColor?.Name,
                    InteriorMaterial = insp.OrderItem?.Vehicle?.InteriorMaterial?.ParamName,
                    BodyType = insp.OrderItem?.Vehicle?.BodyType?.ParamName,
                    YearOfManufactur = insp.OrderItem?.Vehicle?.YearOfManufacture,
                    Vin = insp.OrderItem?.Vehicle?.Vin,
                    EngineCapacity = insp.OrderItem?.Vehicle?.EngineCapacity,
                    EngineNo = insp.OrderItem?.Vehicle?.EngineNo,
                    TaxExpiryDate = insp.OrderItem?.Vehicle?.TaxExpiryDate?.ToString("dd/MM/yyyy"),
                    Odometer = insp.OrderItem?.Vehicle?.Odometer?.ToString("N0"),
                    FuelType = insp.OrderItem?.Vehicle?.FuelType?.ParamName,
                    Transmission = insp.OrderItem?.Vehicle?.Transmission?.ParamName,
                    OwnershipType = insp.OrderItem?.Vehicle?.OwnershipType?.ParamName,
                };

                var documents = await inspectionRepo.GetReportDocuments(insp.Id, formId, ct);

                var tires = new InspectionReportTires();

                if (showTires)
                {
                    tires = await inspectionRepo.GetReportTires(insp.Id, formId, ct);
                }

                var points = await inspectionRepo.GetReportPoints(insp.Id, formId, ct);

                var vehiclePhotos = await inspectionRepo.GetReportVehiclePhotos(insp.Id, formId, ct);
                var damagePhotos = await inspectionRepo.GetReportDamagePhotos(insp.Id, formId, ct);

                foreach (var photo in vehiclePhotos)
                {
                    var imagePath = await GetOptimizedImageFileAsync(
                        photo.StorageKey,
                        tempDirectory,
                        ct);

                    photo.ImageUrl = imagePath is not null
                        ? $"https://report.local/report-images/{Path.GetFileName(imagePath)}"
                        : null;
                }

                foreach (var photo in damagePhotos)
                {
                    var imagePath = await GetOptimizedImageFileAsync(
                        photo.StorageKey,
                        tempDirectory,
                        ct);

                    photo.ImageUrl = imagePath is not null
                        ? $"https://report.local/report-images/{Path.GetFileName(imagePath)}"
                        : null;
                }

                var hasDamagePhotos = damagePhotos.Any(x => !string.IsNullOrWhiteSpace(x.ImageUrl));

                var report = new InspectionReportDto
                {
                    InspectionNo = insp.InspectionNo,
                    InspectionDate = insp.StartedAt?.ToString("dd/MM/yyyy") ?? "-",
                    InspectorNote = insp.RptNote,
                    IsFloodFree = insp.IsFloodFree,
                    IsMajorAccidentFree = insp.IsMajorAccidentFree,
                    ScoreInfo = scoreInfo?.Description,
                    Disclaimer = disclaimer?.Description,
                    MainPhotoUrl = mainPhotoPath,
                    Score = score,
                    Vehicle = vehicleDto,
                    Documents = documents,
                    InspectionPoints = points,
                    Tires = tires,
                    ShowTires = showTires,
                    ShowTestDrive = showTestDrive,
                    ShowEngine = showEngine,
                    VehiclePhotos = vehiclePhotos,
                    DamagePhotos = damagePhotos
                };

                var logoUrl = await GetImageDataUriAsync("logo-title.png", ct);
                var floodIconUrl = await GetImageDataUriAsync(report.IsFloodFree ? "flood_free.png" : "flood.png", ct);
                var majorAccidentIconUrl = await GetImageDataUriAsync(report.IsMajorAccidentFree ? "damage_free.png" : "damage.png", ct);

                var model = new
                {
                    logo_url = logoUrl,
                    inspection_no = report.InspectionNo,
                    inspection_date = report.InspectionDate,

                    vehicle = report.Vehicle,
                    score = report.Score,

                    inspector_note = report.InspectorNote,
                    main_photo_url = mainPhotoPath is not null
                        ? $"https://report.local/report-images/{Path.GetFileName(mainPhotoPath)}"
                        : null,

                    flood_label = report.IsFloodFree
                        ? "Bebas Terendam Banjir"
                        : "Indikasi Terendam Banjir",

                    major_accident_label = report.IsMajorAccidentFree
                        ? "Bebas Tabrakan Besar"
                        : "Indikasi Tabrakan Besar",

                    flood_icon_url = floodIconUrl,
                    major_accident_icon_url = majorAccidentIconUrl,

                    score_info = report.ScoreInfo,
                    disclaimer = report.Disclaimer,

                    show_tires = report.ShowTires,
                    show_engine = report.ShowEngine,
                    show_test_drive = report.ShowTestDrive,

                    documents = report.Documents,
                    tires = report.Tires,
                    inspection_points = report.InspectionPoints,
                    vehicle_photos = report.VehiclePhotos,
                    damage_photos = report.DamagePhotos
                };

                // Render shared header
                var headerHtml = await RenderFileAsync(
                    Path.Combine(templateDirectory, "Shared", "_header.html"),
                    model,
                    ct);

                var documentsHtml = await RenderFileAsync(
                    Path.Combine(templateDirectory, "Shared", "_documents.html"),
                    model,
                    ct);

                var tiresHtml = await RenderFileAsync(
                    Path.Combine(templateDirectory, "Shared", "_tires.html"),
                    model,
                    ct);

                var inspectionPointsHtml = await RenderFileAsync(
                    Path.Combine(templateDirectory, "Shared", "_inspection-points.html"),
                    model,
                    ct);

                // Render page 1
                var page1Content = await RenderFileAsync(
                    Path.Combine(templateDirectory, "Pages", "page-1.html"),
                    model,
                    ct);

                // Prepare page 2 model
                var page2Model = new
                {
                    // Data yang dibutuhkan Page 2
                    documents = report.Documents,
                    tires = report.Tires,
                    inspection_points = report.InspectionPoints,

                    // HTML hasil render partial
                    documents_html = documentsHtml,
                    tires_html = tiresHtml,
                    inspection_points_html = inspectionPointsHtml
                };

                // Render page 2
                var page2Content = await RenderFileAsync(
                    Path.Combine(templateDirectory, "Pages", "page-2.html"),
                    page2Model,
                    ct);

                // Render page 3
                var vehiclePhotosHtml = await RenderFileAsync(
                    Path.Combine(templateDirectory, "Shared", "_vehicle-photos.html"),
                    model,
                    ct);

                var page3Content = await RenderFileAsync(
                    Path.Combine(templateDirectory, "Pages", "page-3.html"),
                    new { vehicle_photos_html = vehiclePhotosHtml },
                    ct);

                string? page4Content = null;

                if (hasDamagePhotos)
                {
                    var damagePhotosHtml = await RenderFileAsync(
                        Path.Combine(templateDirectory, "Shared", "_damage-photos.html"),
                        model,
                        ct);

                    page4Content = await RenderFileAsync(
                        Path.Combine(templateDirectory, "Pages", "page-4.html"),
                        new { damage_photos_html = damagePhotosHtml },
                        ct);
                }

                // Combine pages
                var pages = new List<string>
                {
                    page1Content,
                    page2Content,
                    page3Content
                };

                if (page4Content is not null)
                {
                    pages.Add(page4Content);
                }

                var pageContent = string.Join("""<div class="page-break"></div>""",pages);

                // Load CSS
                var css = await File.ReadAllTextAsync(
                    Path.Combine(stylesDirectory, "report.css"),
                    ct);

                // Load Inter Font
                var fontPath = Path.Combine(
                    Directory.GetParent(templateDirectory)!.FullName,
                    "Fonts",
                    "InterVariable.woff2");

                var fontBytes = await File.ReadAllBytesAsync(fontPath, ct);
                var fontBase64 = Convert.ToBase64String(fontBytes);

                // Embed font into CSS
                var fontCss = $$"""
                @font-face {
                    font-family: 'Inter';
                    src: url(data:font/woff2;base64,{{fontBase64}}) format('woff2');
                    font-style: normal;
                    font-weight: 100 900;
                }
                """;

                css = fontCss + Environment.NewLine + css;

                // Compose layout
                var layoutModel = new
                {
                    report_title = "Laporan Kondisi Kendaraan",
                    report_css = css,
                    header_html = headerHtml,
                    page_content = pageContent
                };

                var html = await RenderFileAsync(
                    Path.Combine(templateDirectory, "Shared", "_layout.html"),
                    layoutModel,
                    ct);

                return await pdfRenderer.RenderAsync(html, tempDirectory, true, ct);
            }
            finally
            {
                if (Directory.Exists(tempDirectory))
                {
                    Directory.Delete(tempDirectory, recursive: true);
                }
            }
        }

        public async Task<byte[]> GenerateSertificateAsync(long inspectionId, CancellationToken ct = default)
        {
            var insp = await inspectionRepo.GetInspectionReport(inspectionId, ct);

            if (insp is null)
                throw new InvalidOperationException("Inspection Not Found");

            var vehicle = insp.OrderItem?.Vehicle;

            var css = await File.ReadAllTextAsync(
                Path.Combine(stylesDirectory, "inspection-sertificate.css"),
                ct);

            var logoUrl = await GetImageDataUriAsync("logo-title.png", ct);
            var watermarkUrl = await GetImageDataUriAsync("logo-title.png", ct);
            var damageIconUrl = await GetImageDataUriAsync(
                insp.IsMajorAccidentFree ? "damage_free.png" : "damage.png",
                ct);
            var floodIconUrl = await GetImageDataUriAsync(
                insp.IsFloodFree ? "flood_free.png" : "flood.png",
                ct);
            var checklistIconUrl = await GetImageDataUriAsync("checklist.png", ct);

            var model = new
            {
                certificate_css = css,
                logo_url = logoUrl,
                watermark_url = watermarkUrl,

                inspection_no = insp.InspectionNo,
                inspection_date = insp.StartedAt?.ToString("dd/MM/yyyy") ?? "-",

                vehicle = new
                {
                    brand = vehicle?.Brand?.Name ?? "-",
                    model = vehicle?.Model?.Name ?? "-",
                    year = vehicle?.YearOfManufacture?.ToString() ?? "-",
                    vin = vehicle?.Vin ?? "-",
                    engine_no = vehicle?.EngineNo ?? "-",
                    plate_no = vehicle?.PlateNo ?? "-"
                },

                odometer = vehicle?.Odometer?.ToString("N0") ?? "-",

                major_accident_icon_url = damageIconUrl,
                major_accident_label = insp.IsMajorAccidentFree
                    ? "BEBAS TABRAKAN BESAR"
                    : "INDIKASI TABRAKAN BESAR",

                flood_icon_url = floodIconUrl,
                flood_label = insp.IsFloodFree
                    ? "BEBAS TERENDAM BANJIR"
                    : "INDIKASI TERENDAM BANJIR",

                checklist_icon_url = checklistIconUrl
            };

            var html = await RenderFileAsync(
                Path.Combine(templateDirectory, "Pages", "page-sertificate.html"),
                model,
                ct);

            return await pdfRenderer.RenderAsync(html, null, false, ct);
        }

        public async Task<InspectionReportGenerateResponse> ReportGenerate(long inspectionId, string username, CancellationToken ct = default)
        {
            var insp = await inspectionRepo.GetInspectionById(inspectionId, ct);

            if (insp is null)
            {
                throw new BusinessException(404, "Inspection tidak ditemukan.");
            }

            var documents = new List<PreviewDocumentDto>();

            if (insp.RptHasGenerate == true)
            {
                if (string.IsNullOrWhiteSpace(insp.RptStorageKeyInt))
                {
                    throw new BusinessException(500, "Inspection report storage key tidak ditemukan.");
                }

                // Report
                var reportUrl = await objectStorageService.GetPresignedUrlAsync(insp.RptStorageKeyInt, 15);

                documents.Add(new PreviewDocumentDto
                {
                    Type = "REPORT",
                    FileName = insp.RptFileName!,
                    FileSize = insp.RptFileSize ?? 0,
                    PreviewUrl = reportUrl,
                    DownloadUrl = reportUrl
                });

                // Certificate
                if (!string.IsNullOrWhiteSpace(insp.CrtStorageKeyInt))
                {
                    var certificateUrl = await objectStorageService.GetPresignedUrlAsync(insp.CrtStorageKeyInt, 15);

                    documents.Add(new PreviewDocumentDto
                    {
                        Type = "CERTIFICATE",
                        FileName = insp.CrtFileName!,
                        FileSize = insp.CrtFileSize ?? 0,
                        PreviewUrl = certificateUrl,
                        DownloadUrl = certificateUrl
                    });
                }

                return new InspectionReportGenerateResponse
                {
                    Documents = documents,
                    InspectionId = insp.Id,
                    InspectionNo = insp.InspectionNo,
                    GeneratedAt = insp.RptGeneratedAt
                };
            }

            var now = DateTime.UtcNow;
            var prefix = $"inspections/{inspectionId}/{now:yyyy/MM}";

            var reportKey = $"{prefix}/internal/inspection-report.pdf";
            var certificateKey = $"{prefix}/internal/inspection-certificate.pdf";

            var reportFileName = $"Inspection Report - {insp.InspectionNo}.pdf";
            var crtFileName = $"Inspection Certificate - {insp.InspectionNo}.pdf";

            var uploadedKeys = new List<string>();

            try
            {
                // 1. Generate Inspection Report
                var reportPdf = await GenerateReportInspectionAsync(inspectionId, ct);
                var reportFileSize = reportPdf.LongLength;

                // 2. Upload Inspection Report to S3 /internal
                await using (var stream = new MemoryStream(reportPdf))
                {
                    await objectStorageService.UploadAsync(
                        stream, reportKey, "application/pdf", ct);
                }

                uploadedKeys.Add(reportKey);

                // 3. Generate Certificate if applicable
                string? generatedCertificateKey = null;
                long certificateFileSize = 0;

                if (insp.HaveSertificate == true)
                {
                    var certificatePdf = await GenerateSertificateAsync(inspectionId, ct);
                    certificateFileSize = certificatePdf.LongLength;

                    await using (var stream = new MemoryStream(certificatePdf))
                    {
                        await objectStorageService.UploadAsync(
                            stream, certificateKey, "application/pdf", ct);
                    }

                    uploadedKeys.Add(certificateKey);
                    generatedCertificateKey = certificateKey;

                    insp.CrtFileSize = certificateFileSize;
                    insp.CrtFileName = crtFileName;
                    insp.CrtStorageKeyInt = certificateKey;
                }
                else
                {
                    insp.CrtFileSize = null;
                    insp.CrtFileName = null;
                    insp.CrtStorageKeyInt = null;
                }

                // 4. Save generated document information
                insp.RptHasGenerate = true;
                insp.RptGeneratedAt = now;
                insp.RptGeneratedBy = username;
                insp.RptFileSize = reportFileSize;
                insp.RptFileName = reportFileName;
                insp.RptStorageKeyInt = reportKey;

                await uow.SaveChangesAsync(ct);

                // 5. Generate Preview URLs
                var reportUrl = await objectStorageService.GetPresignedUrlAsync(
                    reportKey, 15);

                documents.Add(new PreviewDocumentDto
                {
                    Type = "REPORT",
                    FileName = reportFileName,
                    FileSize = reportFileSize,
                    PreviewUrl = reportUrl,
                    DownloadUrl = reportUrl
                });

                if (generatedCertificateKey is not null)
                {
                    var certificateUrl = await objectStorageService.GetPresignedUrlAsync(
                        generatedCertificateKey, 15);

                    documents.Add(new PreviewDocumentDto
                    {
                        Type = "CERTIFICATE",
                        FileName = crtFileName,
                        FileSize = certificateFileSize,
                        PreviewUrl = certificateUrl,
                        DownloadUrl = certificateUrl
                    });
                }

                return new InspectionReportGenerateResponse
                {
                    Documents = documents,
                    InspectionId = insp.Id,
                    InspectionNo = insp.InspectionNo,
                    GeneratedAt = now
                };
            }
            catch
            {
                foreach (var key in uploadedKeys)
                {
                    try
                    {
                        await objectStorageService.DeleteAsync(key, CancellationToken.None);
                    }
                    catch (Exception)
                    {
                        // Log cleanup failure.
                    }
                }

                throw;
            }
        }
    }
}
