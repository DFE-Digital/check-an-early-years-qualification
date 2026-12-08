using Microsoft.AspNetCore.Mvc;

namespace Dfe.EarlyYearsQualification.Web.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController(IConfiguration configuration) : Controller
{
    [HttpGet]
    public IActionResult Get()
    {
        // Set at image build time; lets the release pipeline confirm which build a slot is serving
        var commitSha = configuration["COMMIT_SHA"];

        return Ok(new { commitSha = string.IsNullOrWhiteSpace(commitSha) ? null : commitSha });
    }
}
