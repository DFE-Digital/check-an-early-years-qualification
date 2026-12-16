using Contentful.Core.Models;

namespace Dfe.EarlyYearsQualification.Content.Entities;

public class EmbeddedParagraph : IContent
{
    public SystemProperties Sys { get; set; } = new();

    public string Name { get; set; } = string.Empty;

    public Document? Content { get; init; }

    public string? Heading { get; init; }

    public string? HeadingId { get; init; }

    public bool HasAnchoredHeading => !string.IsNullOrWhiteSpace(Heading) && !string.IsNullOrWhiteSpace(HeadingId);
}