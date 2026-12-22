using Dfe.EarlyYearsQualification.Content.Constants;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.Filters;
using Dfe.EarlyYearsQualification.Content.Services.Entities;
using Dfe.EarlyYearsQualification.Mock.Content;
using Dfe.EarlyYearsQualification.Mock.Helpers;

namespace Dfe.EarlyYearsQualification.UnitTests.Mocks;

[TestClass]
public class MockQualificationsRepositoryTests
{
    private static MockQualificationsRepository CreateRepository()
    {
        var mockFilter = new Mock<IQualificationListFilter>();
        mockFilter.Setup(f => f.ApplyFilters(It.IsAny<List<Qualification>>(),
                                             It.IsAny<int?>(),
                                             It.IsAny<int?>(),
                                             It.IsAny<int?>(),
                                             It.IsAny<string?>(),
                                             It.IsAny<string?>(),
                                             It.IsAny<string?>()))
                 .Returns((List<Qualification> q, int? level, int? m, int? y, string? ao, string? name, string? nation) =>
                 {
                    var filtered = level is > 0
                        ? q.Where(x => x.QualificationLevel == level)
                        : q;

                    if (!string.IsNullOrEmpty(nation))
                    {
                        filtered = filtered.Where(x => x.Nations.Any(n => nation.Equals(n.Name.Replace(" ", "-"), StringComparison.OrdinalIgnoreCase)));
                    }

                    return filtered.ToList();
                 });
                              
        return new MockQualificationsRepository(mockFilter.Object);
    }

    [TestMethod]
#pragma warning disable CA1861
    // An attribute argument must be a constant expression, 'typeof()' expression or array creation
    // expression of an attribute parameter type
    [DataRow(2, new[] { "EYQ-100", "EYQ-101", "EYQ-241", "EYQ-242", "EYQ-301" })]
    [DataRow(3, new[] { "EYQ-103", "EYQ-114", "EYQ-115", "EYQ-240", "EYQ-250", "EYQ-909", "EYQ-302", "EYQ-307", "EYQ-308", "EYQ-309", "EYQ-310" })]
    [DataRow(4, new[] { "EYQ-104", "EYQ-105", "EYQ-303" })]
    [DataRow(5, new[] { "EYQ-106", "EYQ-107", "EYQ-304" })]
    [DataRow(6, new[] { "EYQ-108", "EYQ-109", "EYQ-321" , "EYQ-305" })]
    [DataRow(7, new[] { "EYQ-110", "EYQ-111", "EYQ-306", "EYQ-312" })]
    [DataRow(8, new[] { "EYQ-112", "EYQ-113" })]
#pragma warning restore CA1861
    public async Task GetFilteredQualifications_PassInLevel_ReturnsExpectedQualifications(
        int level, string[] expectedQualificationIds)
    {
        var repository = CreateRepository();

        var results =
            await repository.Get(new QualificationFilterOptions
                                 {
                                     Level = level,
                                     IncludeAllQualifications = false
                                 });

        results.Count.Should().Be(expectedQualificationIds.Length);

        results.Select(q => q.QualificationId).Should().Contain(expectedQualificationIds);
    }

    [TestMethod]
    public async Task GetFilteredQualifications_PassInLevel3_ReturnsQualificationWithAdditionalRequirementQuestions()
    {
        var repository = CreateRepository();
        var results = await repository.Get(new QualificationFilterOptions
                                           {
                                               Level = 3,
                                               IncludeAllQualifications = false
                                           });

        var qualificationWithAdditionalRequirements =
            results.FirstOrDefault(q => q.QualificationId == "EYQ-909");

        qualificationWithAdditionalRequirements.Should().NotBeNull();

        qualificationWithAdditionalRequirements.AdditionalRequirementQuestions.Should().HaveCount(1);

        var additionalRequirementQuestions = qualificationWithAdditionalRequirements.AdditionalRequirementQuestions;

        additionalRequirementQuestions.Should().HaveCount(1);
        additionalRequirementQuestions[0].AnswerToBeFullAndRelevant.Should().Be(true);

        var answers = additionalRequirementQuestions[0].Answers;

        answers[0].Label.Should().Be("Yes");
        answers[0].Value.Should().Be("yes");
        answers[1].Label.Should().Be("No");
        answers[1].Value.Should().Be("no");
    }

    [TestMethod]
    public async Task GetQualificationById_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("test_id");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationLevel.Should().BeGreaterThan(0);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().BeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ108_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-108");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationLevel.Should().BeGreaterThan(0);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ321_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-321");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationLevel.Should().Be(6);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
        result.IsTheQualificationADegree.Should().BeTrue();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ115_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-115");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().Be("EYQ-115");
        result.QualificationLevel.Should().BeGreaterThan(0);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().BeNull();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().BeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ241_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-241");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().Be("EYQ-241");
        result.QualificationLevel.Should().BeGreaterThan(0);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().BeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ242_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-242");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().Be("EYQ-242");
        result.QualificationLevel.Should().BeGreaterThan(0);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().BeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ250_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-250");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().Be("EYQ-250");
        result.QualificationLevel.Should().BeGreaterThan(0);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().BeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ107_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-107");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().Be("EYQ-107");
        result.QualificationLevel.Should().BeGreaterThan(0);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().BeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ105_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-105");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().Be(AwardingOrganisations.Various);
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().Be("EYQ-105");
        result.QualificationLevel.Should().Be(4);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().BeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ109_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-109");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationLevel.Should().BeGreaterThan(0);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ110_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-110");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().Be(AwardingOrganisations.Various);
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().Be("EYQ-110");
        result.QualificationLevel.Should().Be(6);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().BeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualificationById_EYQ111_ReturnsExpectedDetails()
    {
        var repository = CreateRepository();

        var result = await repository.GetById("eyq-111");
        result.Should().NotBeNull();
        result.Should().BeAssignableTo<Qualification>();
        AssertAdditionalRequirements(result);
        result.AwardingOrganisationTitle.Should().NotBeNullOrEmpty();
        result.FromWhichYear.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().NotBeNullOrEmpty();
        result.QualificationId.Should().Be("EYQ-111");
        result.QualificationLevel.Should().BeGreaterThan(0);
        result.QualificationName.Should().NotBeNullOrEmpty();
        result.QualificationNumber.Should().NotBeNullOrEmpty();
        result.ToWhichYear.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions.Should().NotBeNull();
        result.AdditionalRequirementQuestions!.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[0].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[0].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[0].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Question.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].HintTextContent.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].ConfirmationStatement.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].DetailsHeading.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers.Should().NotBeNull();
        result.AdditionalRequirementQuestions[1].Answers.Count.Should().Be(2);
        result.AdditionalRequirementQuestions[1].Answers[0].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[0].Value.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Label.Should().NotBeNullOrEmpty();
        result.AdditionalRequirementQuestions[1].Answers[1].Value.Should().NotBeNullOrEmpty();
        result.RatioRequirements.Should().NotBeNullOrEmpty();
        result.RatioRequirements!.Count.Should().Be(4);
        result.RatioRequirements[0].RatioRequirementName.Should().Be(RatioRequirements.Level2RatioRequirementName);
        result.RatioRequirements[0].RequirementForLevel2Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel2After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel3After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel4After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel5After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel6After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7Before2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForLevel7After2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcBefore2014.Should().BeNull();
        result.RatioRequirements[0].RequirementForQtsEtcAfter2014.Should().BeNull();
        result.RatioRequirements[0].Level3EbrRouteAvailable.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForInJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForAfterJune2016.Should().NotBeNull();
        result.RatioRequirements[0].RequirementForL3PlusBetweenSept14AndMay16.Should().BeNull();
    }

    [TestMethod]
    public async Task GetQualifications_ReturnsAListOfQualifications()
    {
        var result = await MockQualificationsRepository.Get();

        result.Count.Should().Be(5);
    }

    [TestMethod]
    public async Task GetQualifications_ReturnsAQualificationWithAnAdditionalRequirementsQuestion()
    {
        var result = await MockQualificationsRepository.Get();

        result.Count.Should().Be(5);

        var qualificationWithAdditionalRequirements = result[4];
        qualificationWithAdditionalRequirements.AdditionalRequirementQuestions.Should().HaveCount(1);

        var additionalRequirementQuestions = qualificationWithAdditionalRequirements.AdditionalRequirementQuestions;

        additionalRequirementQuestions.Should().HaveCount(1);
        additionalRequirementQuestions[0].AnswerToBeFullAndRelevant.Should().Be(true);

        var answers = additionalRequirementQuestions[0].Answers;

        answers[0].Label.Should().Be("Yes");
        answers[0].Value.Should().Be("yes");
        answers[1].Label.Should().Be("No");
        answers[1].Value.Should().Be("no");
    }

    [TestMethod]
    [DataRow("England", 31)]
    [DataRow("Scotland", 4)]
    [DataRow("Wales", 0)]
    [DataRow("northern-ireland", 3)]
    public async Task GetFilteredQualifications_PassInNation_ReturnsExpectedQualifications(
    string nation, int expectedQualificationCount)
    {
        var repository = CreateRepository();
        
        var results =
            await repository.Get(new QualificationFilterOptions
                                 {
                                     Nation = nation,
                                     IncludeAllQualifications = false
                                 });

        results.Count.Should().Be(expectedQualificationCount);
    }
    
    private static void AssertAdditionalRequirements(Qualification result)
    {
        const string AdditionalRequirementsText = "The course must be assessed within the EYFS in an Early Years setting in England. Please note that the name of this qualification changed in February 2023. Qualifications achieved under either name are full and relevant provided that the start date for the qualification aligns with the date of the name change.";
        const string QualificationNotes = "Notes for this qualification";

    result.AdditionalRequirementsRichText.Should()
              .BeEquivalentTo(ContentfulContentHelper.Paragraph(AdditionalRequirementsText));
        result.AdditionalRequirementsPlainText.Should().Be(AdditionalRequirementsText);
        result.Notes.Should().Be(QualificationNotes);
    }
}