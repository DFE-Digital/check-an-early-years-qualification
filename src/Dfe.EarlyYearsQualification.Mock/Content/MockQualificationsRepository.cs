using Contentful.Core.Models;
using Dfe.EarlyYearsQualification.Content.Constants;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.Filters;
using Dfe.EarlyYearsQualification.Content.Services.Entities;
using Dfe.EarlyYearsQualification.Content.Services.Interfaces;
using Dfe.EarlyYearsQualification.Mock.Helpers;

namespace Dfe.EarlyYearsQualification.Mock.Content;

public class MockQualificationsRepository(IQualificationListFilter qualificationListFilter) : IQualificationsRepository
{
    private const string EnglandNation = "England";
    private const string ScotlandNation = "Scotland";
    private const string NorthernIrelandNation = "Northern Ireland";
    private const string MockAdditionalInformationContent = "The course must be assessed within the EYFS in an Early Years setting in England. Please note that the name of this qualification changed in February 2023. Qualifications achieved under either name are full and relevant provided that the start date for the qualification aligns with the date of the name change.";
    private const string MockNotesContent = "Notes for this qualification";

    public async Task<Qualification?> GetById(string qualificationId)
    {
        var degreeQualification = CreateQtsQualification("EYQ-321", "NCFE",
                                                         AwardingOrganisations.Various, 6);
        degreeQualification.IsTheQualificationADegree = true;

        return qualificationId.ToLower() switch
               {
                   "eyq-250" => await Task.FromResult(CreateQualification("EYQ-250", "BTEC",
                                                                          AwardingOrganisations.Various, 3)),
                   "eyq-105" => await Task.FromResult(CreateQualification("EYQ-105", "BTEC",
                                                                          AwardingOrganisations.Various, 4)),
                   "eyq-107" => await Task.FromResult(CreateQualification("EYQ-107", "BTEC",
                                                                          AwardingOrganisations.Various, 5)),
                   "eyq-109" => await Task.FromResult(CreateQtsQualification("EYQ-109", "BTEC",
                                                                             AwardingOrganisations.Various, 6)),
                   "eyq-110" => await Task.FromResult(CreateQualification("EYQ-110", "BTEC",
                                                                          AwardingOrganisations.Various, 6)),
                   "eyq-111" => await Task.FromResult(CreateQtsQualification("EYQ-111", "BTEC",
                                                                             AwardingOrganisations.Various, 7)),
                   "eyq-108" => await Task.FromResult(CreateQtsQualification("EYQ-108", "BTEC",
                                                                             AwardingOrganisations.Various, 6)),
                   "eyq-115" => await Task.FromResult(CreateQualification("EYQ-115", "NCFE",
                                                                          AwardingOrganisations.Various, 3, false)),
                   "eyq-241" => await Task.FromResult(CreateQualification("EYQ-241", "BTEC",
                                                                          AwardingOrganisations.Various, 2)),
                   "eyq-242" => await Task.FromResult(CreateQualification("EYQ-242", "BA (Hons) Early Childhood Studies", 
                                                                          AwardingOrganisations.Ncfe, 2)),
                   "eyq-321" => await Task.FromResult(degreeQualification),
                   _ => await Task.FromResult(CreateQualification("EYQ-240",
                                                                  "T Level Technical Qualification in Education and Childcare (Specialism - Early Years Educator)",
                                                                  AwardingOrganisations.Ncfe, 3))
               };
    }

    public static Task<List<Qualification>> Get()
    {
        var additionalInfoRichtext = ContentfulContentHelper.Paragraph("Additional requirements rich text");

        return Task.FromResult(new List<Qualification>
                               {
                                   new Qualification("1", "TEST",
                                                     "A awarding organisation", 123),
                                   new Qualification("2", "TEST",
                                                     "B awarding organisation", 123),
                                   new Qualification("3", "TEST",
                                                     "C awarding organisation", 123),
                                   new Qualification("4", "TEST",
                                                     "D awarding organisation", 123),
                                   new Qualification("5", "TEST with additional requirements",
                                                     "E awarding organisation", 123)
                                   {
                                       AdditionalRequirementsRichText = additionalInfoRichtext,
                                       AdditionalRequirementsPlainText = "Additional requirements plain text",
                                       Notes = MockNotesContent,
                                       AdditionalRequirementQuestions =
                                       [
                                           new AdditionalRequirementQuestion
                                           {
                                               Question =
                                                   "Answer 'yes' for this to be full and relevant",
                                               AnswerToBeFullAndRelevant = true,
                                               Answers =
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
                                               ]
                                           }
                                       ],
                                       QualificationNumber = "Q/22/2427"
                                   }
                               });
    }

    public Task<List<Qualification>> Get(QualificationFilterOptions filterOptions)
    {
        const string dupeQualificationName = "dupe qualification name";

        var degreeQualification = CreateQtsQualification("EYQ-321", "NCFE",
                                                         AwardingOrganisations.Ncfe, 6);
        degreeQualification.IsTheQualificationADegree = true;

        const string startDate = "Sep-14";
        const string endDate = "Aug-19";

        var qualifications =
            new List<Qualification>
            {
                CreateQualification("EYQ-100", AwardingOrganisations.Cache, 2, null, endDate),
                CreateQualification("EYQ-101", AwardingOrganisations.Ncfe, 2, startDate, endDate),
                CreateQualification("EYQ-103", AwardingOrganisations.Ncfe, 3, startDate, endDate),
                CreateQualification("EYQ-104", "City & Guilds", 4, startDate, endDate),
                CreateQualification("EYQ-105", "BTEC", AwardingOrganisations.Various, 4),
                CreateQualification("EYQ-106", AwardingOrganisations.Various, 5, startDate, endDate),
                CreateQualification("EYQ-107", "BTEC", AwardingOrganisations.Various, 5),
                CreateQtsQualification("EYQ-108", "BTEC", AwardingOrganisations.Various, 6),
                CreateQualification("EYQ-109", "NNEB National Nursery Examination Board", 6, startDate, endDate),
                CreateQualification("EYQ-110", AwardingOrganisations.Various, 7, startDate, endDate),
                CreateQtsQualification("EYQ-111", "BTEC", AwardingOrganisations.Various, 7),
                CreateQualification("EYQ-112", AwardingOrganisations.Pearson, 8, startDate, endDate),
                CreateQualification("EYQ-113", AwardingOrganisations.Cache, 8, startDate, endDate),
                new Qualification("EYQ-114", dupeQualificationName, AwardingOrganisations.Ncfe, 3)
                {
                    FromWhichYear = startDate,
                    ToWhichYear = endDate,
                    QualificationNumber = "123/345/678",
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        }
                    ]
                },
                new Qualification("EYQ-115", dupeQualificationName, AwardingOrganisations.Ncfe, 3)
                {
                    FromWhichYear = startDate,
                    ToWhichYear = endDate,
                    QualificationNumber = "233/420/12",
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        }
                    ]
                },
                CreateQualification("EYQ-240",
                                    "T Level Technical Qualification in Education and Childcare (Specialism - Early Years Educator)",
                                    AwardingOrganisations.Ncfe, 3),
                CreateQualification("EYQ-241", "BTEC", AwardingOrganisations.Ncfe, 2),
                CreateQualification("EYQ-242", "BA (Hons) Early Childhood Studies", AwardingOrganisations.Ncfe, 2),
                CreateQualification("EYQ-250", "BTEC", AwardingOrganisations.Various, 3),
                degreeQualification,
                CreateQualificationWithAdditionalRequirements("EYQ-909", AwardingOrganisations.Ncfe, 3, startDate,
                                                              endDate),
            
                new Qualification("EYQ-301", "Qualification 301", AwardingOrganisations.Ncfe, 2)
                {
                    StaffChildRatio = 1,
                    FromWhichYear = "Sep-10",
                    ToWhichYear = "Sep-11",
                    QualificationNumber = "123/456/789",
                    EyqlTabs =
                    [
                        new Tab
                        {
                            Heading = "Pre-September 2014",
                            Order = 1
                        }
                    ],
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        }
                    ]
                },
                new Qualification("EYQ-302", "Qualification 302", AwardingOrganisations.Pearson, 3)
                {
                    StaffChildRatio = 3,
                    FromWhichYear = "Sep-10",
                    ToWhichYear = "Sep-11",
                    EyqlTabs =
                    [
                        new Tab
                        {
                            Heading = "Pre-September 2014",
                            Order = 1
                        }
                    ],
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        }
                    ]
                },
                new Qualification("EYQ-303", "Qualification 303", AwardingOrganisations.Edexcel, 4)
                {
                    StaffChildRatio = 4,
                    FromWhichYear = "Sep-15",
                    ToWhichYear = "Sep-16",
                    EyqlTabs =
                    [
                        new Tab
                        {
                            Heading = "Post-September 2014",
                            Order = 2
                        }
                    ],
                    Nations = [
                        new Nation
                        {
                            Name = EnglandNation
                        },
                        new Nation
                        {
                            Name = ScotlandNation
                        },
                        new Nation
                        {
                            Name = NorthernIrelandNation
                        }
                   ]
                },
                new Qualification("EYQ-304", "Qualification 304", AwardingOrganisations.Various, 5)
                {
                    StaffChildRatio = 6,
                    FromWhichYear = "Sep-16",
                    ToWhichYear = "Sep-18",
                    EyqlTabs =
                    [
                        new Tab
                        {
                            Heading = "Post-September 2014",
                            Order = 2
                        }
                    ],
                    Nations = [
                        new Nation
                        {
                            Name = EnglandNation
                        },
                        new Nation
                        {
                            Name = ScotlandNation
                        },
                        new Nation
                        {
                            Name = NorthernIrelandNation
                        }
                   ]
                },
                new Qualification("EYQ-305", "Qualification 305", AwardingOrganisations.Edexcel, 6)
                {
                    StaffChildRatio = 2,
                    FromWhichYear = "Sep-16",
                    ToWhichYear = "Sep-18",
                    EyqlTabs =
                    [
                        new Tab
                        {
                            Heading = "Post-September 2014",
                            Order = 2
                        }

                    ],
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        },
                        new Nation
                        {
                            Name = ScotlandNation
                        },
                        new Nation
                        {
                            Name = NorthernIrelandNation
                        }
                    ]
                },
                new Qualification("EYQ-306", "Qualification 306", AwardingOrganisations.Various, 7)
                {
                    StaffChildRatio = 3,
                    FromWhichYear = "Sep-25",
                    ToWhichYear = null,
                    EyqlTabs =
                    [
                        new Tab
                        {
                            Heading = "Post-September 2024",
                            Order = 3
                        }
                    ],
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        },
                        new Nation
                        {
                            Name = ScotlandNation
                        }
                    ]
                },
                new Qualification("EYQ-312", "Qualification 312", AwardingOrganisations.Various, 7)
                {
                    StaffChildRatio = 3,
                    FromWhichYear = "Sep-24",
                    ToWhichYear = "Aug-25",
                    EyqlTabs =
                    [
                        new Tab
                        {
                            Heading = "Post-September 2024",
                            Order = 3
                        }
                    ]
                },
                new Qualification("EYQ-307", "Degrees at level 6", AwardingOrganisations.Ncfe, 3)
                {
                    FromWhichYear = startDate,
                    ToWhichYear = endDate,
                    QualificationNumber = "123/345/679",
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        }
                    ]
                },
                new Qualification("EYQ-308", "Joint degrees at level 6", AwardingOrganisations.Ncfe, 3)
                {
                    FromWhichYear = startDate,
                    ToWhichYear = endDate,
                    QualificationNumber = "123/345/670",
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        }
                    ]
                },
                new Qualification("EYQ-309", dupeQualificationName, AwardingOrganisations.Ncfe, 3)
                {
                    FromWhichYear = startDate,
                    ToWhichYear = endDate,
                    QualificationNumber = "321/345/679",
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        }
                    ]
                },
                new Qualification("EYQ-310", dupeQualificationName, AwardingOrganisations.Ncfe, 3)
                {
                    FromWhichYear = startDate,
                    ToWhichYear = endDate,
                    QualificationNumber = "231/345/670",
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        }
                    ]
                },
            };

        var results = qualificationListFilter.ApplyFilters(qualifications,
                                                           filterOptions.Level,
                                                           filterOptions.StartDateMonth,
                                                           filterOptions.StartDateYear,
                                                           filterOptions.AwardingOrganisation,
                                                           filterOptions.QualificationName,
                                                           filterOptions.Nation);

        return Task.FromResult(results);
    }

    private static Qualification CreateQualificationWithAdditionalRequirements(
        string qualificationId,
        string awardingOrganisation,
        int level,
        string? startDate,
        string endDate)
    {
        var additionalInfoRichtext = ContentfulContentHelper.Paragraph("Additional requirements rich text");

        return new Qualification(qualificationId,
                                 $"{qualificationId}-test",
                                 awardingOrganisation,
                                 level)
               {
                   FromWhichYear = startDate,
                   ToWhichYear = endDate,
                   QualificationNumber = "ghi/456/123",
                   AdditionalRequirementsPlainText = "Additional requirements plain text",
                   AdditionalRequirementsRichText = additionalInfoRichtext,
                   Notes = MockNotesContent,
                   AdditionalRequirementQuestions =
                   [
                       new AdditionalRequirementQuestion
                       {
                           Question =
                               "Answer 'yes' for this to be full and relevant",
                           AnswerToBeFullAndRelevant = true,
                           Answers =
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
                           ]
                       }
                    ],
                    Nations =
                    [
                        new Nation
                        {
                            Name = EnglandNation
                        }
                    ]
               };
    }

    private static Qualification CreateQualification(string qualificationId, string awardingOrganisation,
                                                     int level, string? startDate, string endDate)
    {
        var additionalInfoRichtext = ContentfulContentHelper.Paragraph("Additional requirements rich text");

        return new Qualification(qualificationId,
                                 $"{qualificationId}-test",
                                 awardingOrganisation,
                                 level)
               {
                   FromWhichYear = startDate,
                   ToWhichYear = endDate,
                   QualificationNumber = "ghi/456/951",
                   AdditionalRequirementsPlainText = "Additional requirements plain text",
                   AdditionalRequirementsRichText = additionalInfoRichtext,
                   Notes = MockNotesContent,
                   Nations = [
                       new Nation
                       {
                           Name = EnglandNation
                       }
                   ]
               };
    }

    private static Qualification CreateQualification(string qualificationId, string qualificationName,
                                                     string awardingOrganisation, int qualificationLevel,
                                                     bool includeAdditionalRequirementQuestions = true)
    {
        var additionalRequirementQuestions = includeAdditionalRequirementQuestions
                                                 ? new List<AdditionalRequirementQuestion>
                                                   {
                                                       new AdditionalRequirementQuestion
                                                       {
                                                           Question = "Test question",
                                                           HintTextContent =
                                                               ContentfulContentHelper
                                                                   .Paragraph("This is the hint text: answer yes for full and relevant"),
                                                           DetailsHeading =
                                                               "This is the details heading",
                                                           DetailsContent =
                                                               ContentfulContentHelper
                                                                   .Paragraph("This is the details content"),
                                                           Answers =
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
                                                           ConfirmationStatement =
                                                               "This is the confirmation statement 1",
                                                           AnswerToBeFullAndRelevant = true
                                                       },
                                                       CreateSecondAdditionalRequirementQuestion(false)
                                                   }
                                                 : null;

        return new Qualification(qualificationId,
                                 qualificationName,
                                 awardingOrganisation,
                                 qualificationLevel)
               {
                   FromWhichYear = "Jan-20",
                   ToWhichYear = "Jan-21",
                   QualificationNumber = "603/5829/4",
                   AdditionalRequirementsRichText = ContentfulContentHelper.Paragraph(MockAdditionalInformationContent),
                   AdditionalRequirementsPlainText = MockAdditionalInformationContent,
                   Notes = MockNotesContent,
                   AdditionalRequirementQuestions = additionalRequirementQuestions,
                   RatioRequirements =
                   [
                       new RatioRequirement
                       {
                           RatioRequirementName =
                               RatioRequirements
                                   .Level2RatioRequirementName,
                           RequirementForLevel2BetweenSept14AndAug19 =
                               ContentfulContentHelper.Paragraph("Level 2 further action required text"),
                           RequirementForInJune2016 =
                               ContentfulContentHelper.Paragraph("Level 2 maybe PFA"),
                           RequirementForAfterJune2016 =
                               ContentfulContentHelper.Paragraph("Level 2 must PFA"),
                           RequirementHeading = "Level 2 Requirements",
                           SummaryCardDefaultContent = SummaryCardDefaultContent
                       },

                       new RatioRequirement
                       {
                           RatioRequirementName =
                               RatioRequirements
                                   .Level3RatioRequirementName,
                           Level3EbrRouteAvailable = Level3Ebr,
                           RequirementForInJune2016 =
                               ContentfulContentHelper.Paragraph("Level 3 must English maybe PFA"),
                           RequirementForAfterJune2016 =
                               ContentfulContentHelper.Paragraph("Level 3 must English must PFA"),
                           RequirementForL3PlusBetweenSept14AndMay16 =
                               ContentfulContentHelper.Paragraph("Level 3 must English"),
                           RequirementHeading = "Level 3 Requirements",
                           SummaryCardDefaultContent = SummaryCardDefaultContent
                       },

                       new RatioRequirement
                       {
                           RatioRequirementName = RatioRequirements.Level6RatioRequirementName,
                           RequirementHeading = "Level 6 Requirements",
                           RequirementForLevel6Before2014 = ContentfulContentHelper.Paragraph("Level 6 must QTS"),
                           RequirementForLevel6After2014 = ContentfulContentHelper.Paragraph("Level 6 must QTS"),
                           SummaryCardDefaultContent = SummaryCardDefaultContent
                       },

                       new RatioRequirement
                       {
                           RatioRequirementName =
                               RatioRequirements
                                   .UnqualifiedRatioRequirementName,
                           SummaryCardDefaultContent = SummaryCardDefaultContent
                       }
                   ],
                   Nations = [
                       new Nation
                       {
                           Name = EnglandNation
                       }
                   ]
        };
    }

    private static Qualification CreateQtsQualification(string qualificationId, string qualificationName,
                                                        string awardingOrganisation, int qualificationLevel)
    {
        return new Qualification(qualificationId,
                                 qualificationName,
                                 awardingOrganisation,
                                 qualificationLevel)
               {
                   FromWhichYear = "Sep-14",
                   ToWhichYear = "Aug-19",
                   QualificationNumber = "603/5829/4",
                   AdditionalRequirementsRichText =
                       ContentfulContentHelper.Paragraph(MockAdditionalInformationContent),
                   AdditionalRequirementsPlainText =
                       MockAdditionalInformationContent,
                   Notes = MockNotesContent,
                   AdditionalRequirementQuestions =
                   [
                       new AdditionalRequirementQuestion
                       {
                           Sys = new SystemProperties
                                 { Id = AdditionalRequirementQuestions.QtsQuestion },
                           Question = "This is the Qts question",
                           HintTextContent =
                               ContentfulContentHelper
                                   .Paragraph("This is the hint text: answer yes for full and relevant"),
                           DetailsHeading =
                               "Qts question heading",
                           DetailsContent =
                               ContentfulContentHelper
                                   .Paragraph("Qts question content"),
                           Answers =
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
                           ConfirmationStatement =
                               "This is the confirmation statement 1",
                           AnswerToBeFullAndRelevant = true
                       },
                       CreateSecondAdditionalRequirementQuestion(true)
                   ],
                   RatioRequirements =
                   [
                       new RatioRequirement
                       {
                           RatioRequirementName =
                               RatioRequirements
                                   .Level2RatioRequirementName,
                           RequirementForLevel2BetweenSept14AndAug19 =
                               ContentfulContentHelper.Paragraph("Level 2 further action required text"),
                           Level3EbrRouteAvailable = Level3Ebr,
                           RequirementForInJune2016 =
                               ContentfulContentHelper.Paragraph("Level 2 maybe PFA"),
                           RequirementForAfterJune2016 =
                               ContentfulContentHelper.Paragraph("Level 2 must PFA"),
                           RequirementHeading = "Level 2 Requirements",
                           SummaryCardDefaultContent = SummaryCardDefaultContent
                       },

                       new RatioRequirement
                       {
                           RatioRequirementName =
                               RatioRequirements
                                   .Level3RatioRequirementName,
                           Level3EbrRouteAvailable = Level3Ebr,
                           RequirementForInJune2016 =
                               ContentfulContentHelper.Paragraph("Level 3 must English maybe PFA"),
                           RequirementForAfterJune2016 =
                               ContentfulContentHelper.Paragraph("Level 3 must English must PFA"),
                           RequirementForL3PlusBetweenSept14AndMay16 =
                               ContentfulContentHelper.Paragraph("Level 3 must English"),
                           RequirementHeading = "Level 3 Requirements",
                           SummaryCardDefaultContent = SummaryCardDefaultContent
                       },

                       new RatioRequirement
                       {
                           RatioRequirementName = RatioRequirements
                               .Level6RatioRequirementName,
                           RequirementHeading = "Level 6 Requirements",
                           RequirementForLevel6Before2014 = Level6MustQts,
                           RequirementForLevel6After2014 = Level6MustQts,
                           RequirementForLevel7Before2014 = Level6MustQts,
                           RequirementForLevel7After2014 = Level6MustQts,
                           EyittRouteAvailable = ContentfulContentHelper.Paragraph("This is the EYITT content"),
                           SummaryCardDefaultContent = SummaryCardDefaultContent
                       },

                       new RatioRequirement
                       {
                           RatioRequirementName =
                               RatioRequirements
                                   .UnqualifiedRatioRequirementName,
                           SummaryCardDefaultContent = SummaryCardDefaultContent
                       }
                   ],
                   IsAutomaticallyApprovedAtLevel6 = false,
                   Nations = [
                       new Nation
                       {
                           Name = EnglandNation
                       }
                   ]
               };
    }

    private static AdditionalRequirementQuestion CreateSecondAdditionalRequirementQuestion(
        bool answerToBeFullAndRelevant)
    {
        return new AdditionalRequirementQuestion
               {
                   Question = "Test question 2",
                   HintTextContent =
                       ContentfulContentHelper
                           .Paragraph("This is the hint text: answer no for full and relevant"),
                   DetailsHeading =
                       "This is the details heading",
                   DetailsContent =
                       ContentfulContentHelper
                           .Paragraph("This is the details content"),
                   Answers =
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
                   ConfirmationStatement =
                       "This is the confirmation statement 2",
                   AnswerToBeFullAndRelevant = answerToBeFullAndRelevant
               };
    }

    private static Document Level3Ebr => ContentfulContentHelper.Paragraph("Level 3 EBR");

    private static Document Level6MustQts => ContentfulContentHelper.Paragraph("Level 6 must QTS");

    private static Document SummaryCardDefaultContent => ContentfulContentHelper.Paragraph("Summary card default content");
}