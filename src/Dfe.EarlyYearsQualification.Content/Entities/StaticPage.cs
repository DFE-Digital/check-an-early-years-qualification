using Contentful.Core.Models;

namespace Dfe.EarlyYearsQualification.Content.Entities;

public class StaticPage
{
    public string Heading { get; init; } = string.Empty;

    public Document? Body { get; init; }

    public NavigationLink? BackButton { get; init; }

    public OpenGraphData? OpenGraph { get; init; }

    public bool IsIndexable { get; init; }

    public BackToTopButton? BackToTopButton { get; init; }

    public bool ShowContentsList { get; init; }

    public GovUkInsetTextModel? InsetText { get; init; }
}