using RahilCore.Application.Abstractions.Persistence;
using RahilCore.Application.Abstractions.Storage;
using RahilCore.Application.Features.Inspections;
using RahilCore.Application.Features.Inspections.Reports;
using RahilCore.Application.Features.MasterParameters;
using RahilCore.Infrastructure.Storage;
using Scriban;
using static System.Net.Mime.MediaTypeNames;

namespace RahilCore.Infrastructure.Reports.Inspection
{
    public sealed class InspectionReportService(
        IHtmlPdfRenderer pdfRenderer,
        IInspectionRepository inspectionRepo,
        IMasterParameterRepository masterParameterRepo,
        IObjectStorageService objectStorageService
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

        private readonly string assetsDirectory = Path.Combine(AppContext.BaseDirectory,"Reports","Inspection","Assets");

        public async Task<byte[]> GenerateAsync(long inspectionId,CancellationToken ct = default)
        {
            var insp = await inspectionRepo.GetInspectionReport(inspectionId, ct);

            if(insp is null)
            {
                throw new InvalidOperationException("Inspection Not Found");
            }

            var scoreInfo = await masterParameterRepo.GetByIdAsync(105, MasterParameterTypes.INSPECTION_INFO_SCORE, ct);
            var disclaimer = await masterParameterRepo.GetByIdAsync(104, MasterParameterTypes.INSPECTION_DISCLAIMER, ct);

            var vehicle = insp.OrderItem?.Vehicle;

            var mainPhotoUrl = !string.IsNullOrWhiteSpace(vehicle?.StorageKey)
                ? await objectStorageService.GetPresignedUrlAsync(
                    vehicle.StorageKey,
                    15)
                : null;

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

            var documents = await inspectionRepo.GetReportDocuments(insp.Id, insp.OrderItem!.InspectionFormId, ct);

            var tires = await inspectionRepo.GetReportTires(insp.Id, insp.OrderItem!.InspectionFormId, ct);

            var points = await inspectionRepo.GetReportPoints(insp.Id, insp.OrderItem!.InspectionFormId, ct);

            var report = new InspectionReportDto
            {
                InspectionNo = insp.InspectionNo,
                InspectionDate = insp.StartedAt?.ToString("dd/MM/yyyy") ?? "-",
                InspectorNote = insp.RptNote,
                IsFloodFree = insp.IsFloodFree,
                IsMajorAccidentFree = insp.IsMajorAccidentFree,
                ScoreInfo = scoreInfo?.Description,
                Disclaimer = disclaimer?.Description,
                MainPhotoUrl = mainPhotoUrl,
                Score = score,
                Vehicle = vehicleDto,
                Documents = documents,
                InspectionPoints = points,
                
            };

            var logoUrl = await GetImageDataUriAsync("logo-title.png",ct);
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
                main_photo_url = report.MainPhotoUrl,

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

                documents = report.Documents,
                tires = report.Tires,
                inspection_points = report.InspectionPoints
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

            // Combine pages
            var pageContent = $"""{page1Content}<div class="page-break"></div>{page2Content}""";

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

            // Convert HTML to PDF
            return await pdfRenderer.RenderAsync(html, ct);
        }

        private static async Task<string> RenderFileAsync(
            string path,
            object model,
            CancellationToken ct)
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

        private async Task<string> GetImageDataUriAsync(string fileName,CancellationToken ct)
        {
            var path = Path.Combine(assetsDirectory, fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException(
                    $"Report asset not found: {path}");

            var bytes = await File.ReadAllBytesAsync(path, ct);

            return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
        }
    }
}
