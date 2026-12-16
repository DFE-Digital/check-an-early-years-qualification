namespace Dfe.EarlyYearsQualification.Web.Models.Content;

public class StaticPageModel
{
    public string Heading { get; init; } = string.Empty;

    public string BodyContent { get; init; } = string.Empty;

    public NavigationLinkModel? BackButton { get; init; }

    public OpenGraphDataModel? OpenGraphData { get; init; }

    public bool IsIndexable { get; init; }

    public BackToTopButtonModel? BackToTopButton { get; init; }

    public List<ContentsListItemModel> ContentsList { get; init; } = [];

    public string InsetTextContent { get; init; } = string.Empty;
}