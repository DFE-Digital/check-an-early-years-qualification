using Contentful.Core.Models;
using Dfe.EarlyYearsQualification.Content.Constants;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.Entities.Help;
using Dfe.EarlyYearsQualification.Content.Services.Interfaces;
using Dfe.EarlyYearsQualification.Mock.Helpers;
using File = Contentful.Core.Models.File;

namespace Dfe.EarlyYearsQualification.Mock.Content;

public class MockContentfulService : IContentService
{
    private static readonly BackToTopButton BackToTopButton = new() { Text = "Back to top" };

    private const string WhereWasTheQualificationAwardedPath = "/questions/where-was-the-qualification-awarded";
    private const string WhatLevelIsTheQualificationPath = "/questions/what-level-is-the-qualification";
    private const string QualificationsPath = "/select-a-qualification-to-check";
    private const string HomePath = "/";
    private const string ThereIsAProblem = "There is a problem";
    private const string CtaButtonText = "Continue";
    private const string MissingMonthAndYearStartedError = "Enter the month and year that the qualification was started";
    private const string MissingMonthStartedDateError = "Enter the month that the qualification was started";
    private const string MissingYearStartedDateError = "Enter the year that the qualification was started";
    private const string FutureStartedDateError = "The date the qualification was started must be in the past";
    private const string MonthOutOfBoundsStartedDateError = "The month the qualification was started must be between 1 and 12";
    private const string YearOutOfBoundsStartedDateError = "The year the qualification was started must be between 1900 and $[actual-year]$";

    public async Task<StaticPage?> GetStaticPageById(string entryId)
    {
        var body = ContentfulContentHelper.Paragraph("Test Static Page Body");

        return entryId switch
               {
                   StaticPages.QualificationsAchievedOutsideTheUk =>
                       await Task.FromResult(CreateStaticPage("Qualifications achieved outside the United Kingdom",
                                                              body, WhereWasTheQualificationAwardedPath)),
                   StaticPages.QualificationsStartedBetweenSept2014AndAug2019 =>
                       await
                           Task.FromResult(CreateStaticPage("Level 2 qualifications started between 1 September 2014 and 31 August 2019",
                                                            body, WhatLevelIsTheQualificationPath)),

                   StaticPages.QualificationsAchievedInScotland =>
                       await Task.FromResult(CreateStaticPage("Qualifications achieved in Scotland",
                                                              body, WhereWasTheQualificationAwardedPath,
                                                              new OpenGraphData
                                                              {
                                                                  Title = "OG Title (page override)",
                                                                  Description = "OG Description (page override)",
                                                                  Domain = "OG Domain",
                                                                  Image = new Asset
                                                                          {
                                                                              File = new File
                                                                                     {
                                                                                         Url = "test/url/og-image-override.png"
                                                                                     }
                                                                          }
                                                              })),

                   StaticPages.QualificationsAchievedInWales =>
                       await Task.FromResult(CreateStaticPage("Qualifications achieved in Wales",
                                                              body, WhereWasTheQualificationAwardedPath)),

                   StaticPages.QualificationsAchievedInNorthernIreland =>
                       await Task.FromResult(CreateStaticPage("Qualifications achieved in Northern Ireland",
                                                              body, WhereWasTheQualificationAwardedPath)),

                   StaticPages.QualificationNotOnTheList =>
                       await Task.FromResult(CreateStaticPage("Qualification not on the list",
                                                              body, QualificationsPath,
                                                              backToTopButton: BackToTopButton)),
                   
                   StaticPages.Level7QualificationStartedBetweenSept2014AndAug2019 =>
                       await
                           Task.FromResult(CreateStaticPage("Level 7 qualifications started between 1 September 2014 and 31 August 2019",
                                                              body, WhatLevelIsTheQualificationPath)),

                   StaticPages.Level7QualificationAfterAug2019 =>
                       await Task.FromResult(CreateStaticPage("Level 7 qualification after aug 2019",
                                                              body, WhatLevelIsTheQualificationPath)),

                    StaticPages.HowToGetACopyOfTheCertificateOrTranscript =>
                       await Task.FromResult(CreateStaticPage("How to get a copy of the certificate or transcript",
                                                              body, "/help/I-need-a-copy-of-the-qualification-certificate-or-transcript")),

                   StaticPages.HowToFindTheLevelOfAQualification =>
                        await Task.FromResult(CreateStaticPage("How to find the level of a qualification",
                                                               body, "/help/I-do-not-know-what-level-the-qualification-is")),
                   
                   StaticPages.HowToFindASuitableCourse =>
                       await Task.FromResult(CreateStaticPage("How to find a suitable course",
                                                              body, "/help/I-want-to-check-whether-a-course-is-approved-before-I-enrol")),

                   StaticPages.EarlyYearsQualificationLevels =>
                       await Task.FromResult(CreateStaticPage("Early years qualification levels",
                                                              EarlyYearsQualificationLevelsBody(),
                                                              WhatLevelIsTheQualificationPath,
                                                              backButtonText: "Back to what level is the qualification",
                                                              backToTopButton: BackToTopButton,
                                                              showContentsList: true,
                                                              insetText: new GovUkInsetTextModel
                                                                         {
                                                                             Content = ContentfulContentHelper.Paragraph("This is the inset text")
                                                                         })),
                   _ => null
               };
    }

    public async Task<StaticPage?> GetStaticPageByRoute(string route)
    {
        var body = ContentfulContentHelper.Paragraph("This is the body of the dynamic route");
        if (route == "find-an-approved-early-years-course")
        {
            var openGraphData = new OpenGraphData
                                {
                                    Title = "Find an approved early years course OG Title",
                                    Description = "Find an approved early years course OG Description",
                                    Domain = "OG Domain"
                                };

            return await Task.FromResult(CreateStaticPage("Dynamic Page Heading",
                                                          body, "/", openGraphData, isIndexable: true));
        }

        return await Task.FromResult(CreateStaticPage("Dynamic Page Heading",
                                                      body, "/"));
    }

    public async Task<CookiesPage?> GetCookiesPage()
    {
        var body = ContentfulContentHelper.Paragraph("Test Cookies Page Body");
        var successBannerContent = ContentfulContentHelper.Paragraph("Test Success Banner Content");
        return await Task.FromResult(new CookiesPage
                                     {
                                         Heading = "Test Cookies Heading",
                                         ButtonText = "Test Cookies Button",
                                         Options =
                                         [
                                             new Option
                                             {
                                                 Label = "Test Option Label 1",
                                                 Value = "test-option-value-1"
                                             },

                                             new Option
                                             {
                                                 Label = "Test Option Label 2",
                                                 Value = "test-option-value-2"
                                             }
                                         ],
                                         ErrorText = "Test Error Text",
                                         SuccessBannerHeading = "Test Success Banner Heading",
                                         Body = body,
                                         SuccessBannerContent = successBannerContent,
                                         BackButton = new NavigationLink
                                                      {
                                                          DisplayText = "TEST",
                                                          Href = "/",
                                                          OpenInNewTab = false
                                                      },
                                         FormHeading = "Test Form Heading"
                                     });
    }
    
    public async Task<QualificationDetailsPage?> GetQualificationDetailsPage(bool userIsCheckingOwnQualification, bool isFullAndRelevant, int level, 
                                                                             int startMonth, int startYear, int awardedMonth, int awardedYear,
                                                                             bool isDegreeSpecificPage, bool isApprovedAtL6SpecificPage)
    {
        var ratioTextForNotFullAndRelevant = ContentfulContentHelper.Paragraph("This is not F&R");
        var ratioTextL3PlusNotFullAndRelevantBetweenSep14AndAug19 =
            ContentfulContentHelper.Paragraph("This is not F&R for L3 between Sep14 & Aug19");
        var ratioTextL3Ebr = ContentfulContentHelper.Paragraph("This is the ratio text L3 EBR");
        
        var labels = new DetailsPageLabels
        {
            AwardingOrgLabel = "Awarding Org Label",
            DateOfCheckLabel = "Test Date Of Check Label",
            LevelLabel = "Test Level Label",
            MainHeader = "Test Main Heading",
            BackButton = new NavigationLink
            {
                DisplayText = "TEST",
                Href = "/confirm-qualification/eyq-240",
                OpenInNewTab = false
            },
            BackToConfirmAnswers = new NavigationLink
            {
                DisplayText = "TEST (back to additional questions)",
                Href = "/qualifications/check-additional-questions/$[qualification-id]$/confirm-answers",
                OpenInNewTab = false
            },
            RatiosHeading = "Test ratio heading",
            RatiosTextL3Ebr = ratioTextL3Ebr,
            RatiosTextNotFullAndRelevant = ratioTextForNotFullAndRelevant,
            RatiosTextL3PlusNotFrBetweenSep14Aug19 =
                                                 ratioTextL3PlusNotFullAndRelevantBetweenSep14AndAug19,
            CheckAnotherQualificationLink = new NavigationLink
            {
                DisplayText = "Check another qualification",
                Href = "/",
                OpenInNewTab = false
            },
            QualificationDetailsSummaryHeader = "Qualification details",
            QualificationNameLabel = "Qualification",
            QualificationStartDateLabel = "Qualification start date",
            QualificationAwardedDateLabel = "Qualification awarded date",
            QualificationResultHeading = "Qualification result heading",
            QualificationResultFrMessageHeading = "Full and relevant",
            QualificationResultFrMessageBody = "Full and relevant body",
            QualificationResultNotFrMessageHeading = "Not full and relevant",
            QualificationResultNotFrMessageBody = "Not full and relevant body",
            QualificationResultNotFrL3MessageHeading = "Not full and relevant L3",
            QualificationResultNotFrL3MessageBody = "Not full and relevant L3 body",
            QualificationResultNotFrL3OrL6MessageHeading = "Not full and relevant L3 or L6",
            QualificationResultNotFrL3OrL6MessageBody = "Not full and relevant L3 or L6 body",
            PrintButtonText = "Print this page",
            PrintInformationBody = ContentfulContentHelper.Paragraph("Print information body"),
            PrintInformationHeading = "Print information heading",
            QualificationNumberLabel = "Qualification Number (QN)"
        };

        var qualificationDetailsPages = new List<QualificationDetailsPage>
        {
            // Manager pages
            CreateDetailsPage(false, false, 2, labels),
            CreateDetailsPage(false, true, 2, labels),
            CreateDetailsPage(false, false, 3, labels),
            CreateDetailsPage(false, true, 3, labels),
            CreateDetailsPage(false, false, 4, labels),
            CreateDetailsPage(false, true, 4, labels),
            CreateDetailsPage(false, false, 5, labels),
            CreateDetailsPage(false, true, 5, labels),
            CreateDetailsPage(false, false, 6, labels),
            CreateDetailsPage(false, true, 6, labels),
            CreateDetailsPage(false, false, 7, labels),
            CreateDetailsPage(false, true, 7, labels),
            // Practitioner pages
            CreateDetailsPage(true, false, 2, labels),
            CreateDetailsPage(true, true, 2, labels),
            CreateDetailsPage(true, false, 3, labels),
            CreateDetailsPage(true, true, 3, labels),
            CreateDetailsPage(true, false, 4, labels),
            CreateDetailsPage(true, true, 4, labels),
            CreateDetailsPage(true, false, 5, labels),
            CreateDetailsPage(true, true, 5, labels),
            CreateDetailsPage(true, false, 6, labels),
            CreateDetailsPage(true, true, 6, labels),
            CreateDetailsPage(true, false, 7, labels),
            CreateDetailsPage(true, true, 7, labels)
            // new QualificationDetailsPage
            // {
            //     IsPractitionerSpecificPage = false,
            //     IsDegreeSpecificPage = false,
            //     IsAutomaticallyApprovedAtLevel6 = false,
            //     IsFullAndRelevant = true,
            //     FromWhichYear = "Sep-14",
            //     ToWhichYear = "Aug-19",
            //     Level = "2",
            //     Name = "Manager page - L2 - F&R",
            //     RequirementsHeading = "Test requirements heading",
            //     RequirementsText = requirementsText,
            //     Labels = labels,
            //     Level2RatioRequirements = ContentfulContentHelper.Paragraph("Level 2 ratio requirement - F&R - L2"),
            //     Level3RatioRequirements = ContentfulContentHelper.Paragraph("Level 3 ratio requirement - F&R - L2"),
            //     Level6RatioRequirements = ContentfulContentHelper.Paragraph("Level 6 ratio requirement - F&R - L2"),
            //     UnqualifiedRatioRequirements = ContentfulContentHelper.Paragraph("Unqualified ratio requirement - F&R - L2")
            // },
            // new QualificationDetailsPage
            // {
            //     IsPractitionerSpecificPage = false,
            //     IsDegreeSpecificPage = false,
            //     IsAutomaticallyApprovedAtLevel6 = false,
            //     IsFullAndRelevant = false,
            //     FromWhichYear = "Sep-19",
            //     ToWhichYear = "Aug-26",
            //     Level = "2",
            //     Name = "Manager page - L2 - Not F&R",
            //     RequirementsHeading = "Test requirements heading",
            //     RequirementsText = requirementsText,
            //     Labels = labels,
            //     Level2RatioRequirements = ContentfulContentHelper.Paragraph("Level 2 ratio requirement - not F&R - L2"),
            //     Level3RatioRequirements = ContentfulContentHelper.Paragraph("Level 3 ratio requirement - not F&R - L2"),
            //     Level6RatioRequirements = ContentfulContentHelper.Paragraph("Level 6 ratio requirement - not F&R - L2"),
            //     UnqualifiedRatioRequirements = ContentfulContentHelper.Paragraph("Unqualified ratio requirement - not F&R - L2")
            // },
            // new QualificationDetailsPage
            // {
            //     IsPractitionerSpecificPage = false,
            //     IsDegreeSpecificPage = false,
            //     IsAutomaticallyApprovedAtLevel6 = false,
            //     IsFullAndRelevant = true,
            //     FromWhichYear = "Sep-14",
            //     ToWhichYear = "Aug-19",
            //     Level = "3",
            //     Name = "Manager page - L3 - F&R",
            //     RequirementsHeading = "Test requirements heading",
            //     RequirementsText = requirementsText,
            //     Labels = labels,
            //     Level2RatioRequirements = ContentfulContentHelper.Paragraph("Level 2 ratio requirement - F&R - L3"),
            //     Level3RatioRequirements = ContentfulContentHelper.Paragraph("Level 3 ratio requirement - F&R - L3"),
            //     Level6RatioRequirements = ContentfulContentHelper.Paragraph("Level 6 ratio requirement - F&R - L3"),
            //     UnqualifiedRatioRequirements = ContentfulContentHelper.Paragraph("Unqualified ratio requirement - F&R - L3")
            // },
            // new QualificationDetailsPage
            // {
            //     IsPractitionerSpecificPage = false,
            //     IsDegreeSpecificPage = false,
            //     IsAutomaticallyApprovedAtLevel6 = false,
            //     IsFullAndRelevant = false,
            //     FromWhichYear = "Sep-19",
            //     ToWhichYear = "Aug-26",
            //     Level = "3",
            //     Name = "Manager page - L3 - Not F&R",
            //     RequirementsHeading = "Test requirements heading",
            //     RequirementsText = requirementsText,
            //     Labels = labels,
            //     Level2RatioRequirements = ContentfulContentHelper.Paragraph("Level 2 ratio requirement - not F&R - L3"),
            //     Level3RatioRequirements = ContentfulContentHelper.Paragraph("Level 3 ratio requirement - not F&R - L3"),
            //     Level6RatioRequirements = ContentfulContentHelper.Paragraph("Level 6 ratio requirement - not F&R - L3"),
            //     UnqualifiedRatioRequirements = ContentfulContentHelper.Paragraph("Unqualified ratio requirement - not F&R - L3")
            // },
            // new QualificationDetailsPage
            // {
            //     IsPractitionerSpecificPage = false,
            //     IsDegreeSpecificPage = false,
            //     IsAutomaticallyApprovedAtLevel6 = false,
            //     IsFullAndRelevant = true,
            //     FromWhichYear = "Sep-11",
            //     ToWhichYear = "Aug-17",
            //     Level = "6",
            //     Name = "Manager page - L6 - F&R",
            //     RequirementsHeading = "This is NF&R practitioner heading",
            //     RequirementsText = ContentfulContentHelper.Paragraph("This is NF&R practitioner text"),
            //     Labels = labels,
            //     Level2RatioRequirements = ContentfulContentHelper.Paragraph("Level 2 ratio requirement"),
            //     Level3RatioRequirements = ContentfulContentHelper.Paragraph("Level 3 ratio requirement"),
            //     Level6RatioRequirements = ContentfulContentHelper.Paragraph("Level 6 ratio requirement"),
            //     UnqualifiedRatioRequirements = ContentfulContentHelper.Paragraph("Unqualified ratio requirement")
            // },
            // new QualificationDetailsPage
            // {
            //     IsPractitionerSpecificPage = true,
            //     IsDegreeSpecificPage = false,
            //     IsAutomaticallyApprovedAtLevel6 = false,
            //     IsFullAndRelevant = true,
            //     FromWhichYear = "Sep-23",
            //     ToWhichYear = "Aug-24",
            //     Level = "3",
            //     Name = "Practitioner page 1",
            //     RequirementsHeading = "This is F&R practitioner heading",
            //     RequirementsText = ContentfulContentHelper.Paragraph("This is F&R practitioner text"),
            //     Labels = labels,
            //     Level2RatioRequirements = ContentfulContentHelper.Paragraph("Level 2 ratio requirement"),
            //     Level3RatioRequirements = ContentfulContentHelper.Paragraph("Level 3 ratio requirement"),
            //     Level6RatioRequirements = ContentfulContentHelper.Paragraph("Level 6 ratio requirement"),
            //     UnqualifiedRatioRequirements = ContentfulContentHelper.Paragraph("Unqualified ratio requirement")
            // },
            // new QualificationDetailsPage
            // {
            //     IsPractitionerSpecificPage = true,
            //     IsDegreeSpecificPage = false,
            //     IsAutomaticallyApprovedAtLevel6 = false,
            //     IsFullAndRelevant = false,
            //     FromWhichYear = "Sep-23",
            //     ToWhichYear = "Aug-24",
            //     Level = "3",
            //     Name = "Practitioner page 2",
            //     RequirementsHeading = "This is NF&R practitioner heading",
            //     RequirementsText = ContentfulContentHelper.Paragraph("This is NF&R practitioner text"),
            //     Labels = labels,
            //     Level2RatioRequirements = ContentfulContentHelper.Paragraph("Level 2 ratio requirement"),
            //     Level3RatioRequirements = ContentfulContentHelper.Paragraph("Level 3 ratio requirement"),
            //     Level6RatioRequirements = ContentfulContentHelper.Paragraph("Level 6 ratio requirement"),
            //     UnqualifiedRatioRequirements = ContentfulContentHelper.Paragraph("Unqualified ratio requirement")
            // },
            // new QualificationDetailsPage
            // {
            //     IsPractitionerSpecificPage = true,
            //     IsDegreeSpecificPage = false,
            //     IsAutomaticallyApprovedAtLevel6 = false,
            //     IsFullAndRelevant = true,
            //     FromWhichYear = "Sep-11",
            //     ToWhichYear = "Aug-17",
            //     Level = "6",
            //     Name = "Practitioner page 3",
            //     RequirementsHeading = "This is NF&R practitioner heading",
            //     RequirementsText = ContentfulContentHelper.Paragraph("This is NF&R practitioner text"),
            //     Labels = labels,
            //     Level2RatioRequirements = ContentfulContentHelper.Paragraph("Level 2 ratio requirement"),
            //     Level3RatioRequirements = ContentfulContentHelper.Paragraph("Level 3 ratio requirement"),
            //     Level6RatioRequirements = ContentfulContentHelper.Paragraph("Level 6 ratio requirement"),
            //     UnqualifiedRatioRequirements = ContentfulContentHelper.Paragraph("Unqualified ratio requirement")
            // }
        };

        return await Task.FromResult(qualificationDetailsPages
                                         .FirstOrDefault(x => x.IsPractitionerSpecificPage == userIsCheckingOwnQualification &&
                                                              x.IsFullAndRelevant == isFullAndRelevant && x.Levels.Contains(level)));
    }

    private QualificationDetailsPage CreateDetailsPage(bool isPractitionerSpecificPage, bool isFullAndRelevant, int level, DetailsPageLabels labels)
    {
        var requirementsHeading = "Test requirements heading";
        var requirementsText = ContentfulContentHelper.Paragraph("This is the requirements text");

        if (isPractitionerSpecificPage)
        {
            if (isFullAndRelevant)
            {
                requirementsHeading = "This is F&R practitioner heading";
                requirementsText = ContentfulContentHelper.Paragraph("This is F&R practitioner text");
            }
            else
            {
                requirementsHeading = "This is NF&R practitioner heading";
                requirementsText = ContentfulContentHelper.Paragraph("This is NF&R practitioner text");
            }
        }
        
        return new QualificationDetailsPage
        {
            IsPractitionerSpecificPage = isPractitionerSpecificPage,
            IsDegreeSpecificPage = false,
            IsAutomaticallyApprovedAtLevel6 = false,
            IsFullAndRelevant = isFullAndRelevant,
            FromWhichYear = "Sep-14",
            ToWhichYear = "Aug-19",
            //Level = level.ToString(),
            Levels = [level],
            Name =
                $"{(isPractitionerSpecificPage ? "Practitioner" : "Manager")} page - L{level} - {(isFullAndRelevant ? "" : "not")} F&R",
            RequirementsHeading = requirementsHeading,
            RequirementsText = requirementsText,
            Labels = labels,
            Level2RatioRequirements =
                ContentfulContentHelper
                    .Paragraph($"Level 2 ratio requirement -{(isFullAndRelevant ? "" : " not")} F&R"),
            Level3RatioRequirements =
                ContentfulContentHelper
                    .Paragraph($"Level 3 ratio requirement -{(isFullAndRelevant ? "" : " not")} F&R"),
            Level6RatioRequirements =
                ContentfulContentHelper
                    .Paragraph($"Level 6 ratio requirement -{(isFullAndRelevant ? "" : " not")} F&R"),
            UnqualifiedRatioRequirements =
                ContentfulContentHelper
                    .Paragraph($"Unqualified ratio requirement -{(isFullAndRelevant ? "" : " not")} F&R")
        };
    }

    public async Task<PhaseBanner?> GetPhaseBannerContent()
    {
        var content = new Document
                      {
                          Content =
                          [
                              ContentfulContentHelper.ParagraphWithEmbeddedLink("Some Text", "Link Text",
                                                                                "LinkHref")
                          ]
                      };

        return await Task.FromResult(new PhaseBanner
                                     {
                                         Content = content,
                                         PhaseName = "Test phase banner name",
                                         Show = true
                                     });
    }

    public async Task<RadioQuestionPage?> GetRadioQuestionPage(string entryId)
    {
        return entryId switch
               {
                   QuestionPages.WhatLevelIsTheQualification =>
                       await Task.FromResult(CreateWhatLevelIsTheQualificationPage()),
                   QuestionPages.WhereWasTheQualificationAwarded =>
                       await Task.FromResult(CreateWhereWasTheQualificationAwardedPage()),
                   QuestionPages.WhenWasTheQualificationStarted =>
                       await Task.FromResult(CreateWhenWasTheQualificationStartedPage()),
                   QuestionPages.AreYouCheckingYourOwnQualification =>
                       await Task.FromResult(CreateAreYouCheckingYourOwnQualificationPage()),
                   _ => throw new NotImplementedException($"No radio question page mock for entry {entryId}")
               };
    }

    public async Task<DatesQuestionPage?> GetDatesQuestionPage(string entryId)
    {
        return entryId switch
               {
                   QuestionPages.WhenWasTheQualificationAwarded =>
                       await Task.FromResult(CreateDatesQuestionPage()),
                   _ => throw new NotImplementedException($"No date question page mock for entry {entryId}")
               };
    }

    public async Task<DropdownQuestionPage?> GetDropdownQuestionPage(string entryId)
    {
        return entryId switch
               {
                   QuestionPages.WhatIsTheAwardingOrganisation =>
                       await Task.FromResult(CreateDropdownPage()),
                   _ => throw new NotImplementedException($"No dropdown question page mock for entry {entryId}")
               };
    }

    public async Task<QualificationListPage?> GetQualificationListPage()
    {
        return await Task.FromResult(new QualificationListPage
                                     {
                                         Header = "Test Header",
                                         BackButton = new NavigationLink
                                                      {
                                                          DisplayText = "TEST",
                                                          Href = "/questions/check-your-answers",
                                                          OpenInNewTab = false
                                                      },
                                         QualificationFoundPrefix = "We found",
                                         SearchButtonText = "Refine",
                                         SearchCriteriaHeading = "Your search",
                                         MultipleQualificationsFoundText = "matching qualifications",
                                         SingleQualificationFoundText = "matching qualification",
                                         PostQualificationListContentHeading = "Post qualification list header",
                                         PostQualificationListContent =
                                             ContentfulContentHelper.Link("Link to not on list advice page",
                                                                          "/advice/qualification-not-on-the-list"),
                                         AnyLevelHeading = "any level",
                                         AnyAwardingOrganisationHeading = "various awarding organisations",
                                         NoResultsText = new Document
                                                          {
                                                              Content =
                                                              [
                                                                  ContentfulContentHelper.ParagraphWithEmbeddedLink(
                                                                   "",
                                                                   "Check your answers",
                                                                   "/questions/check-your-answers",
                                                                   " to make sure they are correct."),
                                                                  ContentfulContentHelper.Paragraph(
                                                                   "If you checked your answers and still cannot find the qualification you are looking for, the qualification may not be recognised as full and relevant.")
                                                                   .Content[0],
                                                                  ContentfulContentHelper.Paragraph(
                                                                   "If a qualification is not recognised as full and relevant, the qualification holder can still work as an unqualified member of staff in an early years setting.")
                                                                   .Content[0],
                                                                  ContentfulContentHelper.ParagraphWithEmbeddedLink(
                                                                   "Go to ",
                                                                   "I cannot find the qualification",
                                                                   "/advice/qualification-not-on-the-list",
                                                                   " for more detail about what to do next.")
                                                              ]
                                                          },
                                         NoMatchingQualificationsHeading = "No matching qualifications were found",
                                         ClearSearchText = "Clear search",
                                         AwardedLocationPrefixText = "awarded in",
                                         StartDatePrefixText = "started in",
                                         AwardedDatePrefixText = "awarded in",
                                         LevelPrefixText = "level",
                                         AwardedByPrefixText = "awarded by",
                                         QualificationNumberLabel = "Qualification Number (QN)",
                                         SearchWithinSingleHeading = "Search within this qualification",
                                         SearchWithinMultipleHeadingFormat = "Search within these {0} qualifications",
                                         EnterKeywordsSingleContent =
                                             "Enter keywords from the qualification name to search within this matching qualification",
                                         EnterKeywordsMultipleContentFormat =
                                             "Enter keywords from the qualification name to search within these {0} matching qualifications",
                                         SearchMatchHeadingFormat = "{0} of {1} qualifications matches \"{2}\".",
                                         SearchNoMatchGuidanceIntroFormat =
                                             "Your search only checks the {0} matching qualifications shown on this page.",
                                         SearchNoMatchGuidance =
                                             ContentfulContentHelper.ParagraphThenUnorderedList(
                                              "Try:",
                                              "double-check your spelling",
                                              "use fewer words in your search",
                                              "use words from the qualification name, rather than the level or awarding organisation name"),
                                         SearchResultsContent =
                                         [
                                             new SearchResultContent
                                             {
                                                 QualificationId = "EYQ-307",
                                                 AdditionalInformation = "Select this if the degree covers just one subject, for example a BA (Hons) Early Childhood Studies."
                                             },
                                             new SearchResultContent
                                             {
                                                 QualificationId = "EYQ-308",
                                                 AdditionalInformation = "Select this if the degree covers 2 or more subjects, for example BA (Hons) Early Childhood Studies and Psychology."
                                             },
                                             new SearchResultContent
                                             {
                                                 QualificationId = "EYQ-309",
                                                 AdditionalInformation = "Content which replaces QN number"
                                             },
                                             new SearchResultContent
                                             {
                                                 QualificationId = "EYQ-310",
                                                 AdditionalInformation = "Content which replaces QN number"
                                             }
                                         ]
                                     });
    }

    public async Task<ConfirmQualificationPage?> GetConfirmQualificationPage()
    {
        return await Task.FromResult(new ConfirmQualificationPage
                                     {
                                         QualificationLabel = "Test qualification label",
                                         BackButton = new NavigationLink
                                                      {
                                                          DisplayText = "Test back button",
                                                          OpenInNewTab = false,
                                                          Href = QualificationsPath
                                                      },
                                         ErrorText = "Test error text",
                                         ButtonText = "Test button text",
                                         LevelLabel = "Test level label",
                                         DateAddedLabel = "Test date added label",
                                         Heading = "Test heading",
                                         PostHeadingContent =
                                             ContentfulContentHelper.Paragraph("The post heading content"),
                                         Options =
                                         [
                                             new Option
                                             {
                                                 Label = "yes",
                                                 Value = "yes"
                                             },
                                             new Option
                                             {
                                                 Label = "no",
                                                 Value = "no"
                                             }
                                         ],
                                         RadioHeading = "Test radio heading",
                                         AwardingOrganisationLabel = "Test awarding organisation label",
                                         ErrorBannerHeading = "Test error banner heading",
                                         ErrorBannerLink = "Test error banner link",
                                         VariousAwardingOrganisationsExplanation =
                                             ContentfulContentHelper
                                                 .Paragraph("Various awarding organisation explanation text"),
                                         AnswerDisclaimerText = "Answer disclaimer text",
                                         NoAdditionalRequirementsButtonText = "Get result",
                                         QualificationNumberLabel = "Qualification Number (QN)",
                                         AdditionalRequirementExplanation = ContentfulContentHelper.Paragraph("Additional Requirement Explanation")
        });
    }

    public async Task<CheckAdditionalRequirementsPage?> GetCheckAdditionalRequirementsPage()
    {
        return await Task.FromResult(new CheckAdditionalRequirementsPage
                                     {
                                         Heading = "Check the additional requirements",
                                         BackButton = new NavigationLink
                                                      {
                                                          DisplayText = "Back",
                                                          Href = QualificationsPath,
                                                          OpenInNewTab = false
                                                      },
                                         PreviousQuestionBackButton = new NavigationLink
                                                                      {
                                                                          DisplayText = "Previous",
                                                                          Href =
                                                                              "/qualifications/check-additional-questions",
                                                                          OpenInNewTab = false
                                                                      },
                                         CtaButtonText = "Get result",
                                         AwardingOrganisationLabel = "Awarding organisation",
                                         QualificationLabel = "Qualification",
                                         QualificationLevelLabel = "Qualification level",
                                         InformationMessage =
                                             "Your result is dependent on the accuracy of the answers you have provided",
                                         ErrorMessage = "This is a test error message",
                                         ErrorSummaryHeading = "There was a problem",
                                         QuestionSectionHeading = "This is the question section heading"
                                     });
    }

    public async Task<ChallengePage?> GetChallengePage()
    {
        return await Task.FromResult(new ChallengePage
                                     {
                                         ErrorHeading = "Test Error Heading",
                                         FooterContent = ContentfulContentHelper.Paragraph("Test Footer Content"),
                                         InputHeading = "Test Input Heading",
                                         MainContent = ContentfulContentHelper.Paragraph("Test Main Content"),
                                         MainHeading = "Test Main Heading",
                                         IncorrectPasswordText = "Test Incorrect Password Text",
                                         MissingPasswordText = "Test Missing Password Text",
                                         SubmitButtonText = "Test Submit Button Text",
                                         ShowPasswordButtonText = "Test Show Password Button Text"
                                     });
    }

    public Task<CannotFindQualificationPage?> GetCannotFindQualificationPage(int level, int startMonth, int startYear, bool isUserCheckingTheirOwnQualification)
    {
        var backButton = new NavigationLink
                         {
                             DisplayText = "TEST",
                             Href = QualificationsPath,
                             OpenInNewTab = false
                         };

        return (level switch
                {
                    3 when isUserCheckingTheirOwnQualification => Task.FromResult(new CannotFindQualificationPage
                                         {
                                             Heading = "This is the practitioner level 3 page",
                                             Body = ContentfulContentHelper.Paragraph("This is the practitioner body text"),
                                             FromWhichYear = "Sep-14",
                                             ToWhichYear = "Aug-19",
                                             BackButton = backButton,
                                             BackToTopButton = BackToTopButton,
                                             IsPractitionerSpecificPage = true
                                         }),
                    3 => Task.FromResult(new CannotFindQualificationPage
                                         {
                                             Heading = "This is the level 3 page",
                                             Body = ContentfulContentHelper.Paragraph("This is the body text"),
                                             FromWhichYear = "Sep-14",
                                             ToWhichYear = "Aug-19",
                                             BackButton = backButton,
                                             BackToTopButton = BackToTopButton,
                                             IsPractitionerSpecificPage = false
                                         }),
                    4 => Task.FromResult(new CannotFindQualificationPage
                                         {
                                             Heading = "This is the level 4 page",
                                             Body = ContentfulContentHelper.Paragraph("This is the body text"),
                                             FromWhichYear = "Sep-19",
                                             ToWhichYear = string.Empty,
                                             BackButton = backButton,
                                             BackToTopButton = BackToTopButton,
                                             IsPractitionerSpecificPage = false
                                         }),
                    _ => Task.FromResult<CannotFindQualificationPage>(null!)
                })!;
    }

    public async Task<CheckAdditionalRequirementsAnswerPage?> GetCheckAdditionalRequirementsAnswerPage()
    {
        return await Task.FromResult(new CheckAdditionalRequirementsAnswerPage
                                     {
                                         BackButton = new NavigationLink
                                                      {
                                                          DisplayText = "Test display text",
                                                          OpenInNewTab = false,
                                                          Href = "/qualifications/check-additional-questions"
                                                      },
                                         ButtonText = "Test button text",
                                         PageHeading = "Test page heading",
                                         AnswerDisclaimerText = "Test answer disclaimer text",
                                         ChangeAnswerText = "Test change answer text"
                                     });
    }

    public async Task<OpenGraphData?> GetOpenGraphData()
    {
        var startPage = await GetStartPage();
        return startPage?.OpenGraph;
    }

    public async Task<CheckYourAnswersPage?> GetCheckYourAnswersPage()
    {
        return await Task.FromResult(new CheckYourAnswersPage
                                     {
                                         PageHeading = "Check your answers",
                                         BackButton = new NavigationLink
                                                      {
                                                          DisplayText = "TEST",
                                                          Href = "/questions/what-is-the-awarding-organisation",
                                                          OpenInNewTab = false
                                                      },
                                         CtaButtonText = CtaButtonText,
                                         ChangeAnswerText = "Change",
                                         AnyAwardingOrganisationText = "Various awarding organisations",
                                         AnyLevelText = "Any level"
                                     });
    }

    public async Task<PreCheckPage?> GetPreCheckPage()
    {
        return await Task.FromResult(new PreCheckPage
                                     {
                                         Header = "Get ready to start the qualification check",
                                         BackButton = new NavigationLink
                                                      {
                                                          DisplayText = "Back",
                                                          Href = "/",
                                                          OpenInNewTab = false
                                                      },
                                         PostHeaderContent =
                                             ContentfulContentHelper.Paragraph("This is the post header content"),
                                         Question = "Do you have all the information you need to complete the check?",
                                         Options =
                                         [
                                             new Option
                                             {
                                                 Label = "Yes",
                                                 Value = "yes"
                                             },

                                             new Option
                                             {
                                                 Label = "No",
                                                 Value = "no"
                                             }
                                         ],
                                         InformationMessage = "You need all the information listed above to get a result. If you do not have it, you will not be able to complete this check.",
                                         CtaButtonText = CtaButtonText,
                                         ErrorBannerHeading = ThereIsAProblem,
                                         ErrorMessage = "Confirm if you have all the information you need to complete the check"
                                     });
    }

    public async Task<Footer?> GetFooter()
    {
        return await Task.FromResult(new Footer
                                     {
                                         LeftHandSideFooterSection = new FooterSection
                                                                         {
                                                                             Body =
                                                                                 ContentfulContentHelper
                                                                                     .Paragraph("This is the left hand side footer content"),
                                                                             Heading = "Left section"
                                                                         },
                                         RightHandSideFooterSection = new FooterSection
                                                                          {
                                                                              Body =
                                                                                  ContentfulContentHelper
                                                                                      .Paragraph("This is the right hand side footer content"),
                                                                              Heading = "Right section"
                                                                          },
                                         NavigationLinks =
                                         [
                                             new NavigationLink
                                             {
                                                 DisplayText = "Privacy notice",
                                                 Href = "/link-to-privacy-notice"
                                             },
                                             new NavigationLink
                                             {
                                                 DisplayText = "Accessibility statement",
                                                 Href = "https://accessibility-statements.education.gov.uk/s/90"
                                             }
                                         ]
                                     });
    }

    public async Task<FeedbackFormPage?> GetFeedbackFormPage(string entryId)
    {
        const string satisfiedOption = "Satisfied";
        const string neutralOption = "Neutral";
        const string confidentOption = "Confident";
        const string dissatisfiedOption = "Dissatisfied";

        return entryId switch
        {
            FeedbackFormPages.FeedbackFormPage =>
                await Task.FromResult(
                    new FeedbackFormPage
                    {
                        Heading = "Give feedback",
                        PostHeadingContent = ContentfulContentHelper.Paragraph("This is the post heading content"),
                        BackButton = new NavigationLink
                        {
                            DisplayText = "Home",
                            Href = "/",
                            OpenInNewTab = false
                        },
                        CtaButtonText = "Submit feedback",
                        Questions =
                        [
                            new FeedbackFormQuestionRadio
                            {
                                Question = "Overall, how satisfied are you with this service?",
                                Options =
                                [
                                    new Option
                                    {
                                        Label = "Very satisfied",
                                        Value = "VerySatisfied"
                                    },
                                    new Option
                                    {
                                        Label = satisfiedOption,
                                        Value = satisfiedOption
                                    },
                                    new Option
                                    {
                                        Label = neutralOption,
                                        Value = neutralOption
                                    },
                                    new Option
                                    {
                                        Label = dissatisfiedOption,
                                        Value = dissatisfiedOption
                                    },
                                    new Option
                                    {
                                        Label = "Very dissatisfied",
                                        Value = "VeryDissatisfied"
                                    }
                                ]
                            },
                            new FeedbackFormQuestionRadio
                            {
                                Question = "How confident are you with the information you received from the service?",
                                Options =
                                [
                                    new Option
                                    {
                                        Label = "Very confident",
                                        Value = "VeryConfident"
                                    },
                                    new Option
                                    {
                                        Label = confidentOption,
                                        Value = confidentOption
                                    },
                                    new Option
                                    {
                                        Label = neutralOption,
                                        Value = neutralOption
                                    },
                                    new Option
                                    {
                                        Label = "Slightly confident",
                                        Value = "SlightlyConfident"
                                    },
                                    new Option
                                    {
                                        Label = "Not at all confident",
                                        Value = "NotAtAllConfident"
                                    }
                                ]
                            },
                            new FeedbackFormQuestionTextArea
                            {
                                Question = "Share any feedback about your experience, including suggestions for how we could improve the service",
                                HintText =
                                    "Do not include personal information, for example the name of the qualification holder"
                            }
                        ],
                        PageSubmittedOn = "Give feedback"
                    }
                ),
            FeedbackFormPages.FeedbackFormHelpConfirmationPage =>
                await Task.FromResult(
                    new FeedbackFormPage
                    {
                        Heading = "Give feedback",
                        PostHeadingContent = ContentfulContentHelper.Paragraph("This is the post heading content"),
                        BackButton = new NavigationLink
                        {
                            DisplayText = "Home",
                            Href = "/",
                            OpenInNewTab = false
                        },
                        CtaButtonText = "Submit feedback",
                        Questions =
                        [
                            new FeedbackFormQuestionRadio
                                {
                                    Question = "Overall, how satisfied are you with this service?",
                                    Options =
                                    [
                                        new Option
                                        {
                                            Label = "Very satisfied",
                                            Value = "VerySatisfied"
                                        },
                                        new Option
                                        {
                                            Label = "Satisfied",
                                            Value = "Satisfied"
                                        },
                                        new Option
                                        {
                                            Label = neutralOption,
                                            Value = neutralOption
                                        },
                                        new Option
                                        {
                                            Label = "Dissatisfied",
                                            Value = "Dissatisfied"
                                        },
                                        new Option
                                        {
                                            Label = "Very dissatisfied",
                                            Value = "VeryDissatisfied"
                                        }
                                    ]
                                },
                                new FeedbackFormQuestionRadio
                                {
                                    Question = "How confident are you with the information you received from the service?",
                                    Options =
                                    [
                                        new Option
                                        {
                                            Label = "Very confident",
                                            Value = "VeryConfident"
                                        },
                                        new Option
                                        {
                                            Label = "Confident",
                                            Value = "Confident"
                                        },
                                        new Option
                                        {
                                            Label = neutralOption,
                                            Value = neutralOption
                                        },
                                        new Option
                                        {
                                            Label = "Slightly confident",
                                            Value = "SlightlyConfident"
                                        },
                                        new Option
                                        {
                                            Label = "Not at all confident",
                                            Value = "NotAtAllConfident"
                                        }
                                    ]
                                },
                                new FeedbackFormQuestionTextArea
                                {
                                    Question = "Share any feedback about your experience, including suggestions for how we could improve the service",
                                    HintText =
                                        "Do not include personal information, for example the name of the qualification holder"
                                }
                        ],
                        PageSubmittedOn = "Help confirmation page"
                    }
                ),
            _ => throw new NotImplementedException($"No feedback page mock for entry {entryId}")
        };
    }

    public async Task<FeedbackFormConfirmationPage?> GetFeedbackFormConfirmationPage()
    {
        return await Task.FromResult(new FeedbackFormConfirmationPage
                                     {
                                         SuccessMessage = "Your feedback has been successfully submitted",
                                         Body =
                                             ContentfulContentHelper
                                                 .Paragraph("Thank you for your feedback. We look at every piece of feedback and will use your comments to make the service better for everyone."),
                                         OptionalEmailHeading = "What happens next",
                                         OptionalEmailBody =
                                             ContentfulContentHelper
                                                 .Paragraph("As you agreed to be contacted about future research, someone from our research team may contact you by email."),
                                         ReturnToHomepageLink = new NavigationLink
                                                                {
                                                                    DisplayText = "Home",
                                                                    Href = "/",
                                                                    OpenInNewTab = false
                                                                }
                                     });
    }

    public async Task<StartPage?> GetStartPage()
    {
        var preCtaButtonContent =
            ContentfulContentHelper.Paragraph("This is the pre cta content");

        var postCtaButtonContent =
            ContentfulContentHelper.Paragraph("This is the post cta content");

        var rightHandSideContent =
            ContentfulContentHelper.Paragraph("This is the right hand content");

        return await Task.FromResult(new StartPage
                                     {
                                         Header = "Test Header",
                                         PreCtaButtonContent = preCtaButtonContent,
                                         CtaButtonText = "Start Button Text",
                                         PostCtaButtonContent = postCtaButtonContent,
                                         RightHandSideContentHeader = "Related content",
                                         RightHandSideContent = rightHandSideContent,
                                         OpenGraph = new OpenGraphData
                                                     {
                                                         Title = "OG Title",
                                                         Description = "OG Description",
                                                         Domain = "OG Domain",
                                                         Image = new Asset
                                                                 {
                                                                     File = new File
                                                                            {
                                                                                Url = "test/url/og-image.png"
                                                                            }
                                                                 }
                                                     }
                                     });
    }

    public async Task<CookiesBanner?> GetCookiesBannerContent()
    {
        var acceptedCookiesContent =
            ContentfulContentHelper.Paragraph("This is the accepted cookie content");

        var cookiesBannerContent =
            ContentfulContentHelper.Paragraph("This is the cookies banner content");

        var rejectedCookieContent =
            ContentfulContentHelper.Paragraph("This is the rejected cookie content");

        return await Task.FromResult(new CookiesBanner
                                     {
                                         AcceptButtonText = "Test Accept Button Text",
                                         AcceptedCookiesContent = acceptedCookiesContent,
                                         CookiesBannerContent = cookiesBannerContent,
                                         CookiesBannerTitle = "Test Cookies Banner Title",
                                         CookiesBannerLinkText = "Test Cookies Banner Text",
                                         HideCookieBannerButtonText = "Test Hide Cookie Banner Button Text",
                                         RejectButtonText = "Test Reject Button Text",
                                         RejectedCookiesContent = rejectedCookieContent
                                     });
    }

    public async Task<RadioQuestionHelpPage?> GetRadioQuestionHelpPage(string entryId)
    {

        if (entryId == RadioQuestionHelpPages.GetHelp)
        {
            return await Task.FromResult(
                new RadioQuestionHelpPage
                {
                    Heading = "Get help with the Check an early years qualification service",
                    PostHeadingContent = ContentfulContentHelper.Paragraph("Use this form to ask a question about a qualification or report a problem with the service or the information it provides.\r\nWe aim to respond to all queries within 5 working days. Complex cases may take longer.\r\n"),
                    ReasonForEnquiryHeading = "Why are you contacting us?",
                    CtaButtonText = CtaButtonText,
                    BackButton = new NavigationLink
                    {
                        DisplayText = "Home",
                        Href = HomePath,
                        OpenInNewTab = false
                    },
                    ErrorBannerHeading = ThereIsAProblem,
                    NoEnquiryOptionSelectedErrorMessage = "Select one option",
                    Options =
                    [
                        new Option
                        { Label = "I need a copy of the qualification certificate or transcript", Value = "INeedACopyOfTheQualificationCertificateOrTranscript" },
                        new Option
                        { Label = "I do not know what level the qualification is", Value = "IDoNotKnowWhatLevelTheQualificationIs" },
                        new Option
                        { Label = "I want to check whether a course is approved before I enrol", Value = "IWantToCheckWhetherACourseIsApprovedBeforeIEnrol" },
                        new Option
                        { Label = "I have a question about a qualification", Value = "QuestionAboutAQualification", Hint = "Some hint text"},
                        new Option
                        { Label = "I am experiencing an issue with the service", Value = "IssueWithTheService" }
                    ]
                }
            );
        }

        return await Task.FromResult(
            new RadioQuestionHelpPage
            {
                Heading = "Check the qualification before contacting us",
                PostHeadingContent = ContentfulContentHelper.Paragraph("<p class=\"govuk-body\">Use the <a href=\"/\" class=\"govuk-link\">check an early years qualification service</a> to confirm if a qualification is approved as full and relevant by the Department for Education.</p><p class=\"govuk-body\">This service may provide you with a quicker response, and you can be assured that the team will not give you an answer different from what is available in the service. </p>\r\n"),
                ReasonForEnquiryHeading = "What do you want to do next?",
                CtaButtonText = CtaButtonText,
                BackButton = new NavigationLink
                {
                    DisplayText = "Back to get help",
                    Href = "help/get-help",
                    OpenInNewTab = false
                },
                ErrorBannerHeading = ThereIsAProblem,
                NoEnquiryOptionSelectedErrorMessage = "Select one option",
                Options =
                [
                    new Option
                    { Label = "Check the qualification using the service", Value = "CheckTheQualificationUsingTheService" },
                    new Option
                    { Label = "Contact the early years qualification team", Value = "ContactTheEarlyYearsQualificationTeam" }
                ],
                PostRadioButtonContent = ContentfulContentHelper.Paragraph("Content after radio buttons"),
            }
        );
    }

    public async Task<HelpQualificationDetailsPage?> GetHelpQualificationDetailsPage()
    {
        return await Task.FromResult(
            new HelpQualificationDetailsPage
            {
                Heading = "What are the qualification details?",
                PostHeadingContent = "We need to know the following qualification details to quickly and accurately respond to any questions you may have.",
                CtaButtonText = CtaButtonText,
                BackButton = new NavigationLink
                {
                    DisplayText = "Back to get help with the Check an early years qualification service",
                    Href = "/help/get-help",
                    OpenInNewTab = false
                },
                QualificationNameHeading = "Qualification name",
                QualificationNameErrorMessage = "Enter the qualification name",
                AwardingOrganisationHeading = "Awarding organisation",
                AwardingOrganisationErrorMessage = "Enter the awarding organisation",
                ErrorBannerHeading = ThereIsAProblem,
                AwardedDateIsAfterStartedDateErrorText = "The awarded date must be after the started date",
                MissingStartedDateOptionErrorMessage = "Select when the qualification was started",
                AwardedDateQuestion = new DateQuestion
                {
                    MonthLabel = "Month",
                    YearLabel = "Year",
                    QuestionHeader = "Award date",
                    QuestionHint = "Enter the date the qualification was awarded so we can tell you if other requirements apply. For example 6 2015.",
                    ErrorBannerLinkText = "Enter the month and year that the qualification was awarded",
                    ErrorMessage = "Enter the date the qualification was awarded",
                    FutureDateErrorBannerLinkText = "The date the qualification was awarded must be in the past",
                    FutureDateErrorMessage = "The date the qualification was awarded must be in the past",
                    MissingMonthErrorMessage = "Enter the month that the qualification was awarded",
                    MissingYearErrorMessage = "Enter the year that the qualification was awarded",
                    MissingMonthBannerLinkText = "Enter the month that the qualification was awarded",
                    MissingYearBannerLinkText = "Enter the year that the qualification was awarded",
                    MonthOutOfBoundsErrorLinkText = "The month the qualification was awarded must be between 1 and 12",
                    MonthOutOfBoundsErrorMessage = "The month the qualification was awarded must be between 1 and 12",
                    YearOutOfBoundsErrorLinkText = "The year the qualification was awarded must be between 1900 and $[actual-year]$",
                    YearOutOfBoundsErrorMessage = "The year the qualification was awarded must be between 1900 and $[actual-year]$"
                },
                BeforeSeptember2014Option = new()
                {
                    Label = "Before 1 September 2014",
                    Value = "Before1September2014"
                },
                AfterSeptember2014Option = new()
                {
                    Label = "On or after 1 September 2014",
                    Value = "OnOrAfter1September2014",
                    StartedQuestion = new()
                    {
                        MonthLabel = "Month",
                        YearLabel = "Year",
                        QuestionHeader = "Start date",
                        QuestionHint = "Enter the specific start date. For example 9 2014.",
                        ErrorBannerLinkText = "Enter the month and the year that the qualification was started",
                        ErrorMessage = "Enter the month and the year that the qualification was started",
                        FutureDateErrorBannerLinkText = "The date the qualification was awarded must be in the past",
                        FutureDateErrorMessage = "The date the qualification was started must be in the past",
                        MissingMonthErrorMessage = "Enter the month that the qualification was started",
                        MissingYearErrorMessage = "Enter the year that the qualification was started",
                        MissingMonthBannerLinkText = "Enter the month that the qualification was started",
                        MissingYearBannerLinkText = "Enter the year that the qualification was started",
                        MonthOutOfBoundsErrorLinkText = "The month the qualification was started must be between 1 and 12",
                        MonthOutOfBoundsErrorMessage = "The month the qualification was started must be between 1 and 12",
                        YearOutOfBoundsErrorLinkText = "The year the qualification was started must be between 1900 and $[actual-year]$",
                        YearOutOfBoundsErrorMessage = "The year the qualification was started must be between 1900 and $[actual-year]$",
                        DateAfterSeptember2014ErrorLinkText = "The date the qualification was started must be on or after September 2014. If it was started before, select Before 1 September 2014",
                        DateAfterSeptember2014ErrorMessage = "The date the qualification was started must be on or after September 2014. If it was started before, select Before 1 September 2014",
                    }
                }
            }
        );
    }

    public async Task<HelpProvideDetailsPage?> GetHelpProvideDetailsPage(string entryId)
    {

        return entryId switch
        {
            HelpPages.HowCanWeHelpYouProvideDetails => await Task.FromResult(
                new HelpProvideDetailsPage
                {
                    Heading = "How can we help you?",
                    PostHeadingContent = "Give as much detail as you can. This helps us give you the right support.",
                    CtaButtonText = CtaButtonText,
                    BackButton = new NavigationLink
                    {
                        DisplayText = "Back to what are the qualification details",
                        Href = "/help/qualification-details",
                        OpenInNewTab = false
                    },
                    AdditionalInformationWarningText = "Do not include any personal information",
                    AdditionalInformationErrorMessage = "Provide information about how we can help you",
                    ErrorBannerHeading = ThereIsAProblem,
                    StaticCharactersRemainingMessage = "You can enter up to $[characters]$ characters",
                    DynamicCharactersRemainingMessage = "You have $[characters]$ characters remaining",
                    SingularCharacterRemainingMessage = "You have 1 character remaining",
                    DynamicTooManyCharactersEnteredMessage = "You have entered $[characters]$ characters too many",
                    SingularTooManyCharactersEnteredMessage = "You have entered 1 character too many",
                    TooManyCharactersEnteredErrorMessage = "Enter $[characters]$ characters or less"
                }
            ),
            HelpPages.TechnicalIssueProvideDetails => await Task.FromResult(
                new HelpProvideDetailsPage
                {
                    Heading = "Tell us about the technical issue",
                    PostHeadingContent = "Give as much detail as you can about the technical issue you are experiencing",
                    CtaButtonText = CtaButtonText,
                    BackButton = new NavigationLink
                    {
                        DisplayText = "Back to get help with the Check an early years qualification service",
                        Href = "/help/get-help",
                        OpenInNewTab = false
                    },
                    AdditionalInformationWarningText = "Do not include any personal information",
                    AdditionalInformationErrorMessage = "Provide information about how we can help you",
                    ErrorBannerHeading = ThereIsAProblem,
                    StaticCharactersRemainingMessage = "You can enter up to $[characters]$ characters",
                    DynamicCharactersRemainingMessage = "You have $[characters]$ characters remaining",
                    SingularCharacterRemainingMessage = "You have 1 character remaining",
                    DynamicTooManyCharactersEnteredMessage = "You have entered $[characters]$ characters too many",
                    SingularTooManyCharactersEnteredMessage = "You have entered 1 character too many",
                    TooManyCharactersEnteredErrorMessage = "Enter $[characters]$ characters or less"
                }
            ),
            _ => null
        };
    }

    public async Task<HelpEmailAddressPage?> GetHelpEmailAddressPage(string entryId)
    {
        return entryId switch
        {
            HelpPages.QualificationQueryEmailAddress =>
                await Task.FromResult(
                    new HelpEmailAddressPage
                    {
                        Heading = "What is your email address?",
                        InvalidEmailAddressErrorMessage = "Enter an email address in the correct format, for example name@example.com",
                        NoEmailAddressEnteredErrorMessage = "Enter an email address",
                        BackButton = new NavigationLink
                        {
                            DisplayText = "Back to how can we help you",
                            Href = "/help/provide-details",
                            OpenInNewTab = false
                        },
                        CtaButtonText = "Send message",
                        ErrorBannerHeading = ThereIsAProblem,
                        PostHeadingContent = "We will only use this email address to reply to your message"
                    }
                ),
            HelpPages.TechnicalIssueEmailAddress =>
                await Task.FromResult(
                    new HelpEmailAddressPage
                    {
                        Heading = "What is your email address?",
                        InvalidEmailAddressErrorMessage = "Enter an email address in the correct format, for example name@example.com",
                        NoEmailAddressEnteredErrorMessage = "Enter an email address",
                        BackButton = new NavigationLink
                        {
                            DisplayText = "Back to tell us about the technical issue",
                            Href = "/help/provide-details",
                            OpenInNewTab = false
                        },
                        CtaButtonText = "Send message",
                        ErrorBannerHeading = ThereIsAProblem,
                        PostHeadingContent = "We will only use this email address if we need more information about the technical issue you are experiencing"
                    }
                ),
            _ => null
        };
    }

    public async Task<HelpConfirmationPage?> GetHelpConfirmationPage(string entryId)
    {
        return entryId switch
        {
            HelpPages.QualificationQueryConfirmation =>
                await Task.FromResult(
                    new HelpConfirmationPage
                    {
                        SuccessMessage = "Message sent",
                        BodyHeading = "What happens next",
                        Body = ContentfulContentHelper.Paragraph("The Check an early years qualification team will reply to your message within 5 working days. Complex cases may take longer.\r\nWe may need to contact you for more information before we can respond.\r\n"),
                        SuccessMessageFollowingText = "Your message was successfully sent to the Check an early years qualification team.",
                        FeedbackFormPage = await GetFeedbackFormPage(FeedbackFormPages.FeedbackFormPage),
                        PostFeedbackFormContent = ContentfulContentHelper.Paragraph("Post Feedback Form Content")
                    }
                ),
            HelpPages.TechnicalIssueConfirmation =>
                await Task.FromResult(
                    new HelpConfirmationPage
                    {
                        SuccessMessage = "Message sent",
                        BodyHeading = "What happens next",
                        Body = ContentfulContentHelper.Paragraph("We may need to contact you for more information about the issue you are experiencing with the service."),
                        SuccessMessageFollowingText = "Your message was successfully sent to the Check an early years qualification team.",
                        FeedbackFormPage = await GetFeedbackFormPage(FeedbackFormPages.FeedbackFormPage),
                        PostFeedbackFormContent = ContentfulContentHelper.Paragraph("Post Feedback Form Content")
                    }
                ),
            _ => null
        };
    }

    public async Task<WebViewPage?> GetWebViewPage()
    {
        return await Task.FromResult(
            new WebViewPage
            {
                IsIndexable = true,
                BackToTopButton = BackToTopButton,
                Heading = "Early Years Qualification List",
                DownloadButtonText = "Download qualification list",
                DownloadHeading = "Download the early years qualification list",
                DownloadSectionContent = ContentfulContentHelper.Paragraph("The download section content"),
                QualificationLevelLabel = "Qualification level",
                StaffChildRatioLabel = "Staff:child ratios",
                FromWhichYearLabel = "From which year",
                ToWhichYearLabel = "To which year",
                AwardingOrganisationLabel = "Awarding organisation",
                QualificationNumberLabel = "Qualification number",
                AdditionalRequirementsLabel = "Additional requirements",
                NotesLabel = "Notes",
                ShowingAllQualificationsLabel = "Showing all the qualifications",
                FilterHeading = "Filter",
                SelectedFiltersHeading = "Selected filters",
                KeywordHeading = "Keywords",
                QualificationStartDateHeading = "Qualification start date",
                NationHeading = "Qualification awarded in",
                QualificationLevelHeading = "Qualification level",
                QualificationStatusHeading = "Qualification status",
                ApplyFiltersButtonContent = "Apply filters",
                NoFiltersSelectedContent = "No filters selected.",
                BackButton = new NavigationLink
                {
                    DisplayText = "Home",
                    Href = "/",
                    OpenInNewTab = false
                },
                NotificationBanner = new NotificationBanner
                {
                    Heading = "Important",
                    Body = ContentfulContentHelper.Paragraph("Notification banner body")
                },
                OpenGraph = new OpenGraphData
                {
                    Title = "EYQL OG Title (page override)",
                    Description = "EYQL OG Description (page override)",
                    Domain = "OG Domain",
                    Image = new Asset
                    {
                        File = new File
                        {
                            Url = "test/url/eyql-og-image-override.png"
                        }
                    }
                },
                StartDateFilters =
                [
                    new Option
                    { Label = "Before September 2014", Value = "Pre-September 2014" },
                    new Option
                    { Label = "On or after September 2014", Value = "Post-September 2014" },
                    new Option
                    { Label = "On or after September 2024", Value = "Post-September 2024" }
                ],
                LevelFilters =
                [
                    new Option
                    { Label = "Level 2", Value = "2" },
                    new Option
                    { Label = "Level 3", Value = "3" },
                    new Option
                    { Label = "Level 4", Value = "4" },
                    new Option
                    { Label = "Level 5", Value = "5" },
                    new Option
                    { Label = "Level 6", Value = "6" },
                    new Option
                    { Label = "Level 7", Value = "7" },
                ],
                NationFilters =
                [
                    new Option
                    { Label = "England", Value = "england" },
                    new Option
                    { Label = "Scotland", Value = "scotland" },
                    new Option
                    { Label = "Wales", Value = "wales" },
                    new Option
                    { Label = "Northern Ireland", Value = "northern-ireland" },
                ],
                QualificationStatusFilters =
                [
                    new Option
                    { Label = "Approved to start now", Value = "approved-to-start-now" }
                ],
                ClearFiltersLinkLabel = "Clear filters",
                NoQualificationsFoundContent = ContentfulContentHelper.Paragraph("No qualifications match the filters you selected."),
                PostHeadingContent = ContentfulContentHelper.Paragraph("This list shows all the qualifications that are approved by the Department for Education as full and relevant."),
                QualificationIsFullAndRelevantContent = ContentfulContentHelper.Paragraph("Check if an early years qualification is approved as full and relevant"),
                SingleQualificationFoundText = "qualification found",
                MultipleQualificationsFoundText = "qualifications found",
                QualificationLevelPostHeaderContent =
                new Document
                {
                    Content =
                          [
                              ContentfulContentHelper.ParagraphWithEmbeddedLink("", "Check English equivalents of Scottish levels",
                                                                                "/advice/scottish-qualification-levels")
                          ]
                }
            }
        );
    }

    private static RadioQuestionPage CreateAreYouCheckingYourOwnQualificationPage()
    {
        var options = new List<IOptionItem>
                      {
                          new Option
                          {
                              Label = "Yes, I am checking my own qualification", Value = "yes"
                          },
                          new Option
                          {
                              Label = "No, I am checking someone else's qualification", Value = "no"
                          }
                      };

        return CreateRadioQuestionPage("Are you checking your qualification or someone else's?", options, "/");
    }

    private static RadioQuestionPage CreateWhereWasTheQualificationAwardedPage()
    {
        var options = new List<IOptionItem>
                      {
                          new Option
                          {
                              Label = "England", Value = "england"
                          },
                          new Option
                          {
                              Label = "Scotland", Value = "scotland"
                          },
                          new Option
                          {
                              Label = "Wales", Value = "wales"
                          },
                          new Option
                          {
                              Label = "Northern Ireland", Value = "northern-ireland"
                          },
                          new Divider
                          {
                              Text = "or"
                          },
                          new Option
                          {
                              Label = "Outside the United Kingdom",
                              Value = "outside-uk"
                          }
                      };

        return CreateRadioQuestionPage("Where was the qualification awarded?", options, "/");
    }

    private static RadioQuestionPage CreateWhenWasTheQualificationStartedPage()
    {
        var options = new List<IOptionItem>
                      {
                          new Option
                          {
                              Label = "Before 1 September 2014", Value = "Before1September2014"
                          },
                          new RadioButtonAndDateInput
                          {
                              Label = "On or after 1 September 2014", Value = "OnOrAfter1September2014", StartedQuestion = new DateQuestion
                              {
                                  MonthLabel = "Month",
                                  YearLabel = "Year",
                                  QuestionHeader = "When was the qualification started?",
                                  QuestionHint = "Enter the month and year that the qualification was started. For example 9 2013.",
                                  ErrorBannerLinkText = MissingMonthAndYearStartedError,
                                  ErrorMessage = MissingMonthAndYearStartedError,
                                  FutureDateErrorBannerLinkText = FutureStartedDateError,
                                  FutureDateErrorMessage = FutureStartedDateError,
                                  MissingMonthErrorMessage = MissingMonthStartedDateError,
                                  MissingYearErrorMessage = MissingYearStartedDateError,
                                  MissingMonthBannerLinkText = MissingMonthStartedDateError,
                                  MissingYearBannerLinkText = MissingYearStartedDateError,
                                  MonthOutOfBoundsErrorLinkText = MonthOutOfBoundsStartedDateError,
                                  MonthOutOfBoundsErrorMessage = MonthOutOfBoundsStartedDateError,
                                  YearOutOfBoundsErrorLinkText = YearOutOfBoundsStartedDateError,
                                  YearOutOfBoundsErrorMessage = YearOutOfBoundsStartedDateError,
                                  DateAfterSeptember2014ErrorLinkText = "The date the qualification was started must be on or after 1 September 2014",
                                  DateAfterSeptember2014ErrorMessage = "The date the qualification was started must be on or after 1 September 2014"
                              }
                          }
                      };

        return CreateRadioQuestionPage("When was the qualification started?", options, "/questions/where-was-the-qualification-awarded");
    }

    private static RadioQuestionPage CreateWhatLevelIsTheQualificationPage()
    {
        var options = new List<IOptionItem>
                      {
                          new Option
                          {
                              Label = "Level 2", Value = "2"
                          },
                          new Option
                          {
                              Label = "Level 3", Value = "3"
                          },
                          new Option
                          {
                              Label = "Level 4", Value = "4"
                          },
                          new Option
                          {
                              Label = "Level 5", Value = "5"
                          },
                          new Option
                          {
                              Label = "Level 6", Value = "6", Hint = "Some hint text"
                          },
                          new Option
                          {
                              Label = "Level 7", Value = "7"
                          },
                          new Option
                          {
                              Label = "Not Sure", Value ="0"
                          }
                      };
        var page = CreateRadioQuestionPage("What level is the qualification?", options,
                                           "/questions/when-was-the-qualification-awarded");

        return new RadioQuestionPage
               {
                   Question = page.Question,
                   Options = page.Options,
                   CtaButtonText = page.CtaButtonText,
                   ErrorMessage = page.ErrorMessage,
                   BackButton = page.BackButton,
                   ErrorBannerHeading = page.ErrorBannerHeading,
                   ErrorBannerLinkText = page.ErrorBannerLinkText,
                   PostHeadingContent = new Document
                                        {
                                            Content =
                                            [
                                                ContentfulContentHelper.ParagraphWithEmbeddedLink("Find out more about ",
                                                    "early years qualification levels",
                                                    "/advice/early-years-qualification-levels",
                                                    ".")
                                            ]
                                        }
               };
    }

    private static RadioQuestionPage CreateRadioQuestionPage(string question, List<IOptionItem> options,
                                                             string backButtonUrl)
    {
        return new RadioQuestionPage
               {
                   Question = question,
                   Options = options,
                   CtaButtonText = CtaButtonText,
                   ErrorMessage = "Test error message",
                   BackButton = new NavigationLink
                                {
                                    DisplayText = "TEST",
                                    Href = backButtonUrl,
                                    OpenInNewTab = false
                                },
                   ErrorBannerHeading = ThereIsAProblem,
                   ErrorBannerLinkText = "Test error banner link text",
                   AdditionalInformationBody =
                       ContentfulContentHelper.Paragraph("This is the additional information body"),
                   AdditionalInformationHeader = "This is the additional information header"
               };
    }

    private static DatesQuestionPage CreateDatesQuestionPage()
    {
        return new DatesQuestionPage
               {
                   Question = "When was the qualification awarded?",
                   BackButton = new NavigationLink
                                {
                                    DisplayText = "TEST",
                                    Href = "/questions/when-was-the-qualification-started",
                                    OpenInNewTab = false
                                },
                   CtaButtonText = CtaButtonText,
                   ErrorBannerHeading = ThereIsAProblem,
                   AwardedDateIsAfterStartedDateErrorText = "Error- AwardedDateIsAfterStartedDateErrorText",
                   AwardedQuestion = CreateDatesQuestionPage("awarded- ")
               };
    }

    private static DateQuestion CreateDatesQuestionPage(string prefix)
    {
        return new DateQuestion
               {
                   MonthLabel = prefix + "Test Month Label",
                   YearLabel = prefix + "Test Year Label",
                   QuestionHeader = prefix + "Test Question Hint Header",
                   QuestionHint = prefix + "Test Question Hint",
                   ErrorBannerLinkText = prefix + "Test error banner link text",
                   ErrorMessage = prefix + "Test Error Message",
                   FutureDateErrorBannerLinkText = prefix + "Future date error message banner link",
                   FutureDateErrorMessage = prefix + "Future date error message",
                   MissingMonthErrorMessage = prefix + "Missing Month Error Message",
                   MissingYearErrorMessage = prefix + "Missing Year Error Message",
                   MissingMonthBannerLinkText = prefix + "Missing Month Banner Link Text",
                   MissingYearBannerLinkText = prefix + "Missing Year Banner Link Text",
                   MonthOutOfBoundsErrorLinkText = prefix + "Month Out Of Bounds Error Link Text",
                   MonthOutOfBoundsErrorMessage = prefix + "Month Out Of Bounds Error Message",
                   YearOutOfBoundsErrorLinkText = prefix + "Year Out Of Bounds Error Link Text",
                   YearOutOfBoundsErrorMessage = prefix + "Year Out Of Bounds Error Message"
               };
    }

    private static DropdownQuestionPage CreateDropdownPage()
    {
        return new DropdownQuestionPage
               {
                   Question = "Test Dropdown Question",
                   ErrorMessage = "Test Error Message",
                   CtaButtonText = "Test Button Text",
                   DefaultText = "Test Default Dropdown Text",
                   DropdownHeading = "Test Dropdown Heading",
                   NotInListText = "Test Not In The List",
                   NotInListHintText = "Test Not In The List Hint Text",
                   PageParagraph = "Test Page Paragraph",
                   BackButton = new NavigationLink
                                {
                                    DisplayText = "TEST",
                                    Href = "/questions/what-level-is-the-qualification",
                                    OpenInNewTab = false
                                },
                   ErrorBannerHeading = ThereIsAProblem,
                   ErrorBannerLinkText = "Test error banner link text",
                   AdditionalInformationBody =
                       ContentfulContentHelper.Paragraph("This is the additional information body"),
                   AdditionalInformationHeader = "This is the additional information header"
               };
    }

    private static StaticPage CreateStaticPage(string heading, Document body, string backButtonUrl,
                                               OpenGraphData? openGraphData = null, 
                                               string backButtonText = "TEST", 
                                               bool isIndexable = false,
                                               BackToTopButton? backToTopButton = null,
                                               bool showContentsList = false,
                                               GovUkInsetTextModel? insetText = null)
    {
        return new StaticPage
               {
                   Body = body,
                   Heading = heading,
                   BackButton = new NavigationLink
                                {
                                    DisplayText = backButtonText,
                                    Href = backButtonUrl,
                                    OpenInNewTab = false
                                },
                   OpenGraph = openGraphData,
                   IsIndexable = isIndexable,
                   BackToTopButton = backToTopButton,
                   ShowContentsList = showContentsList,
                   InsetText = insetText
               };
    }

    private static Document EarlyYearsQualificationLevelsBody()
    {
        return new Document
               {
                   Content =
                   [
                       new Paragraph { Content = [new Text { Value = "Test Static Page Body" }] },
                       ContentfulContentHelper.EmbeddedParagraphWithHeading("Level 2 qualifications", "level-2",
                                                                            "Level 2 body text"),
                       ContentfulContentHelper.EmbeddedParagraphWithHeading("Level 3 qualifications", "level-3",
                                                                            "Level 3 body text")
                   ]
               };
    }
}