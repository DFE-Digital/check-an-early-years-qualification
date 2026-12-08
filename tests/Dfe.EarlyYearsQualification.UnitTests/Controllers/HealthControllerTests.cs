using Dfe.EarlyYearsQualification.Web.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Dfe.EarlyYearsQualification.UnitTests.Controllers;

[TestClass]
public class HealthControllerTests
{
    private static HealthController CreateController(string? commitSha)
    {
        var configuration = new ConfigurationBuilder()
                            .AddInMemoryCollection(new Dictionary<string, string?> { ["COMMIT_SHA"] = commitSha })
                            .Build();

        return new HealthController(configuration);
    }

    [TestMethod]
    public void HealthController_Get_ReturnsOK()
    {
        var controller = CreateController(null);
        var result = controller.Get();

        result.Should().NotBeNull();
        result.Should().BeOfType<OkObjectResult>();
    }

    [TestMethod]
    public void HealthController_Get_CommitShaSet_ReturnsCommitShaInBody()
    {
        var controller = CreateController("abc123");

        var result = controller.Get() as OkObjectResult;

        result.Should().NotBeNull();
        result.Value.Should().BeEquivalentTo(new { commitSha = "abc123" });
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void HealthController_Get_CommitShaNotSet_ReturnsNullCommitSha(string? commitSha)
    {
        var controller = CreateController(commitSha);

        var result = controller.Get() as OkObjectResult;

        result.Should().NotBeNull();
        result.Value.Should().BeEquivalentTo(new { commitSha = (string?)null });
    }
}
