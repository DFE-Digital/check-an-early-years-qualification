using Dfe.EarlyYearsQualification.Web.Models.Content.QuestionModels;

namespace Dfe.EarlyYearsQualification.Web.Models.Content;

public class EarlyYearsQualificationListModel
{
    public NavigationLinkModel? BackButton { get; init; }

    public OpenGraphDataModel? OpenGraphData { get; init; }

    public bool IsIndexable { get; init; }

    public string Heading { get; init; } = string.Empty;
    
    public string PostHeadingContent { get; init; } = string.Empty;

    public string DownloadHeading { get; init; } = string.Empty;

    public string DownloadSectionContent { get; init; } = string.Empty;

    public string DownloadButtonText { get; init; } =  string.Empty;

    public string QualificationLevelLabel { get; init; } = string.Empty;

    public string StaffChildRatioLabel { get; init; } = string.Empty;

    public string FromWhichYearLabel { get; init; } = string.Empty;

    public string ToWhichYearLabel { get; init; } = string.Empty;

    public string AwardingOrganisationLabel { get; init; } =  string.Empty;

    public string QualificationNumberLabel { get; init; } =  string.Empty;

    public string AdditionalRequirementsLabel { get; init; } = string.Empty;

    public string NotesLabel { get; init; } = string.Empty;

    public string ShowingAllQualificationsLabel { get; set; } =  string.Empty;

    public List<QualificationWebViewModel> Qualifications { get; init; } = [];

    public string NoQualificationsFoundContent { get; init; } = string.Empty;

    public string CheckIfAnEarlyYearsQualificationIsFullAndRelevantContent { get; init; } = string.Empty;

    public string MultipleQualificationsFoundText { get; init; } = string.Empty;

    public string SingleQualificationFoundText { get; init; } = string.Empty;

    public string QualificationLevelPostHeaderContent { get; init; } = string.Empty;

    // Filters content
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

    // Filters
    public List<IOptionItemModel> StartDateFilters { get; set; } = [];

    public List<IOptionItemModel> LevelFilters { get; set; } = [];

    public List<IOptionItemModel> NationFilters { get; set; } = [];

    public List<IOptionItemModel> QualificationStatusFilters { get; set; } = [];

    public string QualificationLevelFilter { get; set; } = string.Empty;

    public string QualificationStartDateFilter { get; set; } = string.Empty;

    public string NationFilter { get; set; } = string.Empty;

    public string SearchTermFilter { get; set; } = string.Empty;

    public string QualificationStatusFilter { get; set; } = string.Empty;

    public string SelectedNationFilterLabel { get; init; } = string.Empty;

    public string SelectedStartDateFilterLabel { get; init; } = string.Empty;

    public string SelectedQualificationStatusFilterLabel { get; init; } = string.Empty;

    public bool HasFilters
    {
        get
        {
            return !string.IsNullOrWhiteSpace(SearchTermFilter) ||
                   !string.IsNullOrWhiteSpace(QualificationStartDateFilter) ||
                   !string.IsNullOrWhiteSpace(QualificationLevelFilter) ||
                   !string.IsNullOrWhiteSpace(NationFilter) ||
                   !string.IsNullOrWhiteSpace(QualificationStatusFilter);
        }
    }

    public NotificationBannerModel? NotificationBanner { get; init; }

    public BackToTopButtonModel? BackToTopButton { get; init; }

    public bool IsProductionEnvironment { get; init; } = true;
}