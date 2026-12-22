using Contentful.Core.Models;

namespace Dfe.EarlyYearsQualification.Content.Entities;

public class WebViewPage
{
    public NavigationLink? BackButton { get; init; }

    public string Heading { get; init; } = string.Empty;

    public Document PostHeadingContent { get; init; } = new Document();

    public string DownloadHeading { get; init; } = string.Empty;
    
    public Document DownloadSectionContent { get; init; } = new Document();

    public string DownloadButtonText { get; init; } = string.Empty;

    public string QualificationLevelLabel { get; init; } = string.Empty;

    public string StaffChildRatioLabel { get; init; } = string.Empty;

    public string FromWhichYearLabel { get; init; } = string.Empty;

    public string ToWhichYearLabel { get; init; } = string.Empty;

    public string AwardingOrganisationLabel { get; init; } = string.Empty;

    public string QualificationNumberLabel { get; init; } = string.Empty;

    public string AdditionalRequirementsLabel  { get; init; } = string.Empty;

    public string NotesLabel { get; init; } = string.Empty;

    public string ShowingAllQualificationsLabel { get; init; } = string.Empty;

    public Document NoQualificationsFoundContent { get; init; } = new Document();

    public Document QualificationIsFullAndRelevantContent { get; init; } = new Document();

    public string FilterHeading { get; init; } = string.Empty;

    public string SelectedFiltersHeading { get; init; } = string.Empty;

    public string KeywordHeading { get; init; } = string.Empty;

    public string QualificationStartDateHeading { get; init; } = string.Empty;

    public string QualificationLevelHeading { get; init; } = string.Empty;

    public string NationHeading { get; init; } = string.Empty;

    public string QualificationStatusHeading { get; init; } = string.Empty;

    public string ApplyFiltersButtonContent { get; init; } = string.Empty;

    public string ClearFiltersLinkLabel { get; init; } = string.Empty;

    public string NoFiltersSelectedContent { get; init; } = string.Empty;

    public List<IOptionItem> StartDateFilters { get; init; } = [];

    public List<IOptionItem> LevelFilters { get; init; } = [];

    public List<IOptionItem> NationFilters { get; init; } = [];

    public List<IOptionItem> QualificationStatusFilters { get; init; } = [];

    public string MultipleQualificationsFoundText { get; init; } = string.Empty;

    public string SingleQualificationFoundText { get; init; } = string.Empty;

    public Document QualificationLevelPostHeaderContent { get; init; } = new Document();

    public NotificationBanner? NotificationBanner { get; init; }

    public OpenGraphData? OpenGraph { get; init; }

    public bool IsIndexable { get; init; }

    public BackToTopButton? BackToTopButton { get; init; }
}