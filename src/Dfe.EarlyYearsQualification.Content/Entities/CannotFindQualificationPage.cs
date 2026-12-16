using Contentful.Core.Models;

namespace Dfe.EarlyYearsQualification.Content.Entities;

public class CannotFindQualificationPage
{
    public string FromWhichYear { get; init; } = string.Empty;

    public string ToWhichYear { get; init; } = string.Empty;

    public string Heading { get; init; } = string.Empty;

    public Document? Body { get; init; }

    public NavigationLink? BackButton { get; init; }

    public bool IsPractitionerSpecificPage { get; init; }

    public BackToTopButton? BackToTopButton { get; init; }

    public bool ShowContentsList { get; init; }

    public GovUkInsetTextModel? InsetText { get; init; }
}