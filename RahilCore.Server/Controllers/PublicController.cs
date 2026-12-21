using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RahilCore.Application.Features.Public;

namespace RahilCore.Server.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/public/inspections")]
    public class PublicController(IPublicService publicInspectionService) : Controller
    {
        [HttpGet("{token}/report")]
        public async Task<IActionResult> GetReport([FromRoute] string token,CancellationToken ct)
        {
            var url = await publicInspectionService.GetReportUrl(token, ct);

            Response.Headers.CacheControl = "no-store";

            return Redirect(url);
        }

        [HttpGet("{token}/certificate")]
        public async Task<IActionResult> GetCertificate([FromRoute] string token,CancellationToken ct)
        {
            var url = await publicInspectionService.GetCertificateUrl(token, ct);

            Response.Headers.CacheControl = "no-store";

            return Redirect(url);
        }
    }
}
