using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.Services.Entities;
using Dfe.EarlyYearsQualification.Content.Services.Interfaces;
using Dfe.EarlyYearsQualification.Content.Validators;
using Dfe.EarlyYearsQualification.Web.Constants;
using Dfe.EarlyYearsQualification.Web.Services.DatesAndTimes;
using Dfe.EarlyYearsQualification.Web.Mappers.Interfaces;
using Dfe.EarlyYearsQualification.Web.Models.Content;
using Dfe.EarlyYearsQualification.Web.Services.UserJourneyCookieService;
using Dfe.EarlyYearsQualification.Web.Services.WebView;

namespace Dfe.EarlyYearsQualification.UnitTests.Services.WebView;

[TestClass]
public class WebViewServiceTests
{
    [TestMethod]
    public async Task GetWebViewPage_ReturnsPageFromContentService()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var expectedPage = new WebViewPage();
        mockContentService.Setup(x => x.GetWebViewPage()).ReturnsAsync(expectedPage);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetWebViewPage();

        // Assert
        result.Should().Be(expectedPage);
        mockContentService.Verify(x => x.GetWebViewPage(), Times.Once);
    }

    [TestMethod]
    public async Task GetWebViewPage_ReturnsNull_WhenContentServiceReturnsNull()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        mockContentService.Setup(x => x.GetWebViewPage()).ReturnsAsync((WebViewPage?)null);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetWebViewPage();

        // Assert
        result.Should().BeNull();
        mockContentService.Verify(x => x.GetWebViewPage(), Times.Once);
    }

    [TestMethod]
    public async Task MapWebViewPageContentToViewModelAsync_MapsContentCorrectly()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var content = new WebViewPage();
        var filters = new WebViewFilters
        {
            SearchTerm = "Qualification",
            QualificationLevel = "3",
            QualificationStartDate = "Pre-September 2014",
        };
        var qualifications = new List<Qualification>
        {
            new("EYQ-1", "Qualification 1", "Org 1", 3)
            {
                FromWhichYear = "Sep-11",
                ToWhichYear = "Sep-13",
                EyqlTabs = new List<Tab>
                {
                    new() { Heading = "Pre-September 2014" }
                }
            }
        };
        var expectedModel = new EarlyYearsQualificationListModel();

        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(filters);
        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                                             q => q.IncludeAllQualifications == true && q.Level == 3 && q.QualificationName == "Qualification")))
                                    .ReturnsAsync(qualifications);

        const bool isProductionEnvironment = true;
        
        mockWebViewPageMapper.Setup(x => x.Map(content, filters, It.IsAny<List<Qualification>>(), isProductionEnvironment))
            .ReturnsAsync(expectedModel);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.MapWebViewPageContentToViewModelAsync(content, isProductionEnvironment);

        // Assert
        result.Should().Be(expectedModel);
        mockUserJourneyCookieService.Verify(x => x.GetWebViewFilters(), Times.Once);
        mockQualificationsRepository.Verify(x => x.Get(It.Is<QualificationFilterOptions>(
                                                        q => q.IncludeAllQualifications == true && q.Level == 3 && q.QualificationName == "Qualification")), Times.Once);
        mockWebViewPageMapper.Verify(x => x.Map(content, filters, It.IsAny<List<Qualification>>(), isProductionEnvironment), Times.Once);
    }

    [TestMethod]
    public async Task GetQualifications_WithEmptySearchTerm_PassesNullAsSearchCriteria()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "",
            QualificationLevel = "",
            QualificationStartDate = ""
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3)
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true)))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(1);
        result[0].Should().Be(qualifications[0]);
        mockQualificationsRepository.Verify(x => x.Get(It.Is<QualificationFilterOptions>(
                                                        q => q.IncludeAllQualifications == true)), Times.Once);
    }

    [TestMethod]
    public async Task GetQualifications_WithWhitespaceSearchTerm_PassesNullAsSearchCriteria()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "   ",
            QualificationLevel = "",
            QualificationStartDate = ""
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3)
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true)))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(1);
        mockQualificationsRepository.Verify(x => x.Get(It.Is<QualificationFilterOptions>(
                                                        q => q.IncludeAllQualifications == true)), Times.Once);
    }

    [TestMethod]
    public async Task GetQualifications_WithValidSearchTerm_PassesSearchTermAsSearchCriteria()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "test search",
            QualificationLevel = "",
            QualificationStartDate = ""
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3)
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true && q.QualificationName == "test search")))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(1);
        mockQualificationsRepository.Verify(x => x.Get(It.Is<QualificationFilterOptions>(
                                                        q => q.IncludeAllQualifications == true && q.QualificationName == "test search")), Times.Once);
    }

    [TestMethod]
    public async Task GetQualifications_WithValidQualificationLevel_ParsesLevelCorrectly()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "",
            QualificationLevel = "5",
            QualificationStartDate = ""
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 5)
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true && q.Level == 5)))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(1);
        mockQualificationsRepository.Verify(x => x.Get(It.Is<QualificationFilterOptions>(
                                                        q => q.IncludeAllQualifications == true && q.Level == 5)), Times.Once);
    }

    [TestMethod]
    public async Task GetQualifications_WithInvalidQualificationLevel_UsesZero()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "",
            QualificationLevel = "invalid",
            QualificationStartDate = ""
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3)
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true)))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(1);
        mockQualificationsRepository.Verify(x => x.Get(It.Is<QualificationFilterOptions>(
                                                        q => q.IncludeAllQualifications == true)), Times.Once);

    }

    [TestMethod]
    public async Task GetQualifications_WithValidNation_PassesNationToRepository()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = string.Empty,
            QualificationLevel = string.Empty,
            QualificationStartDate = string.Empty,
            Nation = "Northern-Ireland"
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3)
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true && q.Nation == "Northern-Ireland")))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(1);
        mockQualificationsRepository.Verify(x => x.Get(It.Is<QualificationFilterOptions>(
                                                        q => q.IncludeAllQualifications == true && q.Nation == "Northern-Ireland")), Times.Once);
    }

    [TestMethod]
    public async Task GetQualifications_WithWhitespaceNation_PassesNullNationToRepository()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = string.Empty,
            QualificationLevel = string.Empty,
            QualificationStartDate = string.Empty,
            Nation = "   "
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3)
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true)))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(1);
        mockQualificationsRepository.Verify(x => x.Get(It.Is<QualificationFilterOptions>(
                                                        q => q.IncludeAllQualifications == true)), Times.Once);
    }

    [TestMethod]
    public async Task GetQualifications_WithStartDateFilter_FiltersQualificationsByStartDate()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "",
            QualificationLevel = "",
            QualificationStartDate = "Pre-September 2014"
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3)
            {
                EyqlTabs = new List<Tab>
                {
                    new() { Heading = "Pre-September 2014" }
                }
            },
            new("Q2", "Qualification 2", "Org 2", 3)
            {
                EyqlTabs = new List<Tab>
                {
                    new() { Heading = "Post-September 2014" }
                }
            },
            new("Q3", "Qualification 3", "Org 3", 3)
            {
                EyqlTabs = new List<Tab>
                {
                    new() { Heading = "Pre-September 2014" }
                }
            }
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true)))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(q => q.QualificationId == "Q1");
        result.Should().Contain(q => q.QualificationId == "Q3");
        result.Should().NotContain(q => q.QualificationId == "Q2");
    }

    [TestMethod]
    public async Task GetQualifications_WithEmptyStartDateFilter_ReturnsAllQualifications()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "",
            QualificationLevel = "",
            QualificationStartDate = ""
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3),
            new("Q2", "Qualification 2", "Org 2", 3)
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true)))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(2);
    }

    [TestMethod]
    public async Task GetQualifications_OrdersByLevelThenName()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "",
            QualificationLevel = "",
            QualificationStartDate = ""
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Z Qualification", "Org 1", 5),
            new("Q2", "A Qualification", "Org 2", 5),
            new("Q3", "B Qualification", "Org 3", 3),
            new("Q4", "A Qualification", "Org 4", 3)
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true)))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(4);
        result[0].QualificationId.Should().Be("Q4"); // Level 3, A Qualification
        result[1].QualificationId.Should().Be("Q3"); // Level 3, B Qualification
        result[2].QualificationId.Should().Be("Q2"); // Level 5, A Qualification
        result[3].QualificationId.Should().Be("Q1"); // Level 5, Z Qualification
    }

    [TestMethod]
    public void ApplyFilters_SetsFiltersCorrectly()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var existingFilters = new WebViewFilters
        {
            SearchTerm = "old",
            QualificationLevel = "2",
            QualificationStartDate = "Pre-September 2014",
            Nation = "Wales"
        };

        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(existingFilters);

        var model = new EarlyYearsQualificationListModel
        {
            SearchTermFilter = "new search",
            QualificationStartDateFilter = "Post-September 2014",
            QualificationLevelFilter = "3",
            NationFilter = "Northern-Ireland"
        };

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.ApplyFilters(model);

        // Assert
        existingFilters.SearchTerm.Should().Be("new search");
        existingFilters.QualificationStartDate.Should().Be("Post-September 2014");
        existingFilters.QualificationLevel.Should().Be("3");
        existingFilters.Nation.Should().Be("Northern-Ireland");
        mockUserJourneyCookieService.Verify(x => x.GetWebViewFilters(), Times.Once);
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(existingFilters), Times.Once);
    }

    [TestMethod]
    public void RemoveFilter_RemovesQualificationLevel_WhenFilterContainsQualificationLevel()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "test",
            QualificationLevel = "3",
            QualificationStartDate = "Pre-September 2014",
            Nation = "Wales"
        };

        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(filters);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.RemoveFilter("qualification-level");

        // Assert
        filters.QualificationLevel.Should().BeEmpty();
        filters.SearchTerm.Should().Be("test");
        filters.QualificationStartDate.Should().Be("Pre-September 2014");
        filters.Nation.Should().Be("Wales");
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(filters), Times.Once);
    }

    [TestMethod]
    public void RemoveFilter_RemovesStartDate_WhenFilterContainsStartDate()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "test",
            QualificationLevel = "3",
            QualificationStartDate = "Post-September 2014",
            Nation = "Scotland"
        };

        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(filters);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.RemoveFilter("start-date");

        // Assert
        filters.QualificationStartDate.Should().BeEmpty();
        filters.SearchTerm.Should().Be("test");
        filters.QualificationLevel.Should().Be("3");
        filters.Nation.Should().Be("Scotland");
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(filters), Times.Once);
    }

    [TestMethod]
    public void RemoveFilter_RemovesSearchTerm_WhenFilterContainsSearchTerm()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "test",
            QualificationLevel = "3",
            QualificationStartDate = "Post-September 2014",
            Nation = "England"
        };

        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(filters);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.RemoveFilter("search-term");

        // Assert
        filters.SearchTerm.Should().BeEmpty();
        filters.QualificationLevel.Should().Be("3");
        filters.QualificationStartDate.Should().Be("Post-September 2014");
        filters.Nation.Should().Be("England");
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(filters), Times.Once);
    }

    [TestMethod]
    public void RemoveFilter_RemovesNation_WhenFilterContainsNation()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "test",
            QualificationLevel = "3",
            QualificationStartDate = "Post-September 2014",
            Nation = "Northern-Ireland"
        };

        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(filters);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.RemoveFilter("nation");

        // Assert
        filters.Nation.Should().BeEmpty();
        filters.SearchTerm.Should().Be("test");
        filters.QualificationLevel.Should().Be("3");
        filters.QualificationStartDate.Should().Be("Post-September 2014");
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(filters), Times.Once);
    }

    [TestMethod]
    public void RemoveFilter_RemovesMultipleFilters_WhenFilterContainsMultipleKeywords()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "test",
            QualificationLevel = "3",
            QualificationStartDate = "Post-September 2014",
            Nation = "Wales"
        };

        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(filters);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.RemoveFilter("qualification-level-start-date");

        // Assert
        filters.QualificationLevel.Should().BeEmpty();
        filters.QualificationStartDate.Should().BeEmpty();
        filters.SearchTerm.Should().Be("test");
        filters.Nation.Should().Be("Wales");
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(filters), Times.Once);
    }

    [TestMethod]
    public void RemoveFilter_DoesNothing_WhenFilterDoesNotMatchAnyKeyword()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "test",
            QualificationLevel = "3",
            QualificationStartDate = "Post-September 2014",
            Nation = "Scotland"
        };

        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(filters);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.RemoveFilter("unknown-filter");

        // Assert
        filters.SearchTerm.Should().Be("test");
        filters.QualificationLevel.Should().Be("3");
        filters.QualificationStartDate.Should().Be("Post-September 2014");
        filters.Nation.Should().Be("Scotland");
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(filters), Times.Once);
    }

    [TestMethod]
    public async Task GetQualifications_WithStartDateFilter_FiltersOutQualificationsWithNullEyqlTabs()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "",
            QualificationLevel = "",
            QualificationStartDate = "Post-September 2014"
        };

        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3)
            {
                EyqlTabs = new List<Tab>
                {
                    new() { Heading = "Post-September 2014" }
                }
            },
            new("Q2", "Qualification 2", "Org 2", 3), // No EyqlTabs
            new("Q3", "Qualification 3", "Org 3", 3)
            {
                EyqlTabs = new List<Tab>()
            }
        };

        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true)))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.GetQualifications(filters);

        // Assert
        result.Should().HaveCount(1);
        result[0].QualificationId.Should().Be("Q1");
    }

    [TestMethod]
    public async Task MapWebViewPageContentToViewModelAsync_WithEmptyFilters_ReturnsModel()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var content = new WebViewPage();
        var filters = new WebViewFilters
        {
            SearchTerm = "",
            QualificationLevel = "",
            QualificationStartDate = ""
        };
        var qualifications = new List<Qualification>
        {
            new("Q1", "Qualification 1", "Org 1", 3)
        };
        var expectedModel = new EarlyYearsQualificationListModel();

        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(filters);
        mockQualificationsRepository.Setup(x => x.Get(It.Is<QualificationFilterOptions>(
                                                       q => q.IncludeAllQualifications == true)))
                                    .ReturnsAsync(qualifications);
        
        const bool isProductionEnvironment = true;
        
        mockWebViewPageMapper.Setup(x => x.Map(content, filters, It.IsAny<List<Qualification>>(), isProductionEnvironment))
            .ReturnsAsync(expectedModel);

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        var result = await service.MapWebViewPageContentToViewModelAsync(content, isProductionEnvironment);

        // Assert
        result.Should().Be(expectedModel);
        mockUserJourneyCookieService.Verify(x => x.GetWebViewFilters(), Times.Once);
        mockQualificationsRepository.Verify(x => x.Get(It.Is<QualificationFilterOptions>(
                                                        q => q.IncludeAllQualifications == true)), Times.Once);
    }

    [TestMethod]
    public void SetWebViewFilters_CallsUserJourneyCookieService()
    {
        // Arrange
        var mockContentService = new Mock<IContentService>();
        var mockWebViewPageMapper = new Mock<IWebViewPageMapper>();
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();

        var filters = new WebViewFilters
        {
            SearchTerm = "test",
            QualificationLevel = "3",
            QualificationStartDate = "Post-September 2014"
        };

        var service = new WebViewService(
            mockContentService.Object,
            mockWebViewPageMapper.Object,
            mockUserJourneyCookieService.Object,
            mockQualificationsRepository.Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.SetWebViewFilters(filters);

        // Assert
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(filters), Times.Once);
    }

    [TestMethod]
    public async Task GetQualifications_WithApprovedToStartNowFilter_ReturnsOnlyQualificationsWithNullOrFutureEndDate()
    {
        // Arrange
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();
        var mockDateValidator = new Mock<IDateValidator>();
        var mockDateTimeAdapter = new Mock<IDateTimeAdapter>();

        mockDateTimeAdapter.Setup(x => x.Now()).Returns(new DateTime(2026, 12, 16));
        mockDateValidator.Setup(x => x.GetDate(null)).Returns((DateOnly?)null);
        mockDateValidator.Setup(x => x.GetDate("Aug-25")).Returns(new DateOnly(2025, 8, 28));
        mockDateValidator.Setup(x => x.GetDate("Aug-27")).Returns(new DateOnly(2027, 8, 28));
        mockDateValidator.Setup(x => x.GetDate("Dec-26")).Returns(new DateOnly(2026, 12, 28));

        var qualifications = new List<Qualification>
                             {
                                 new("Q1", "No end date", "Org", 3) { ToWhichYear = null },
                                 new("Q2", "Ended", "Org", 3) { ToWhichYear = "Aug-25" },
                                 new("Q3", "Ends next year", "Org", 3) { ToWhichYear = "Aug-27" },
                                 new("Q4", "Ends this month", "Org", 3) { ToWhichYear = "Dec-26" }
                             };

        mockQualificationsRepository.Setup(x => x.Get(It.IsAny<QualificationFilterOptions>()))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            new Mock<IContentService>().Object,
            new Mock<IWebViewPageMapper>().Object,
            new Mock<IUserJourneyCookieService>().Object,
            mockQualificationsRepository.Object,
            mockDateValidator.Object,
            mockDateTimeAdapter.Object);

        // Act
        var result = await service.GetQualifications(new WebViewFilters
                                                     {
                                                         QualificationStatus = QualificationStatusFilters.ApprovedToStartNow
                                                     });

        // Assert
        result.Select(q => q.QualificationId).Should().BeEquivalentTo("Q1", "Q3", "Q4");
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("unknown-status")]
    public async Task GetQualifications_WithoutApprovedToStartNowFilter_DoesNotFilterByEndDate(string qualificationStatus)
    {
        // Arrange
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();
        var mockDateValidator = new Mock<IDateValidator>();
        var mockDateTimeAdapter = new Mock<IDateTimeAdapter>();

        var qualifications = new List<Qualification>
                             {
                                 new("Q1", "No end date", "Org", 3) { ToWhichYear = null },
                                 new("Q2", "Ended", "Org", 3) { ToWhichYear = "Aug-19" }
                             };

        mockQualificationsRepository.Setup(x => x.Get(It.IsAny<QualificationFilterOptions>()))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            new Mock<IContentService>().Object,
            new Mock<IWebViewPageMapper>().Object,
            new Mock<IUserJourneyCookieService>().Object,
            mockQualificationsRepository.Object,
            mockDateValidator.Object,
            mockDateTimeAdapter.Object);

        // Act
        var result = await service.GetQualifications(new WebViewFilters { QualificationStatus = qualificationStatus });

        // Assert
        result.Should().HaveCount(2);
        mockDateValidator.Verify(x => x.GetDate(It.IsAny<string?>()), Times.Never);
        mockDateTimeAdapter.Verify(x => x.Now(), Times.Never);
    }

    [TestMethod]
    public async Task GetQualifications_WithApprovedToStartNowAndIncompatibleStartDateFilter_ReturnsNoQualifications()
    {
        // Arrange
        var mockQualificationsRepository = new Mock<IQualificationsRepository>();
        var mockDateValidator = new Mock<IDateValidator>();
        var mockDateTimeAdapter = new Mock<IDateTimeAdapter>();

        mockDateTimeAdapter.Setup(x => x.Now()).Returns(new DateTime(2026, 12, 16));
        mockDateValidator.Setup(x => x.GetDate("Aug-19")).Returns(new DateOnly(2019, 8, 28));

        var qualifications = new List<Qualification>
                             {
                                 new("Q1", "Pre 2014 qualification", "Org", 3)
                                 {
                                     ToWhichYear = "Aug-19",
                                     EyqlTabs = [new Tab { Heading = "Pre-September 2014" }]
                                 },
                                 new("Q2", "Current qualification", "Org", 3)
                                 {
                                     ToWhichYear = null,
                                     EyqlTabs = [new Tab { Heading = "Post-September 2024" }]
                                 }
                             };

        mockQualificationsRepository.Setup(x => x.Get(It.IsAny<QualificationFilterOptions>()))
                                    .ReturnsAsync(qualifications);

        var service = new WebViewService(
            new Mock<IContentService>().Object,
            new Mock<IWebViewPageMapper>().Object,
            new Mock<IUserJourneyCookieService>().Object,
            mockQualificationsRepository.Object,
            mockDateValidator.Object,
            mockDateTimeAdapter.Object);

        // Act
        var result = await service.GetQualifications(new WebViewFilters
                                                     {
                                                         QualificationStartDate = "Pre-September 2014",
                                                         QualificationStatus = QualificationStatusFilters.ApprovedToStartNow
                                                     });

        // Assert
        result.Should().BeEmpty();
    }

    [TestMethod]
    public void ApplyFilters_SetsQualificationStatusFilter()
    {
        // Arrange
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(new WebViewFilters());

        var service = new WebViewService(
            new Mock<IContentService>().Object,
            new Mock<IWebViewPageMapper>().Object,
            mockUserJourneyCookieService.Object,
            new Mock<IQualificationsRepository>().Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.ApplyFilters(new EarlyYearsQualificationListModel
                             {
                                 QualificationStatusFilter = QualificationStatusFilters.ApprovedToStartNow
                             });

        // Assert
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(It.Is<WebViewFilters>(
                                                     f => f.QualificationStatus == QualificationStatusFilters.ApprovedToStartNow)),
                                            Times.Once);
    }

    [TestMethod]
    public void RemoveFilter_RemovesQualificationStatus_WhenFilterContainsQualificationStatus()
    {
        // Arrange
        var mockUserJourneyCookieService = new Mock<IUserJourneyCookieService>();
        mockUserJourneyCookieService.Setup(x => x.GetWebViewFilters()).Returns(new WebViewFilters
            {
                QualificationLevel = "3",
                QualificationStatus = QualificationStatusFilters.ApprovedToStartNow
            });

        var service = new WebViewService(
            new Mock<IContentService>().Object,
            new Mock<IWebViewPageMapper>().Object,
            mockUserJourneyCookieService.Object,
            new Mock<IQualificationsRepository>().Object,
            new Mock<IDateValidator>().Object,
            new Mock<IDateTimeAdapter>().Object);

        // Act
        service.RemoveFilter($"qualification-status-{QualificationStatusFilters.ApprovedToStartNow}");

        // Assert
        mockUserJourneyCookieService.Verify(x => x.SetWebViewFilters(It.Is<WebViewFilters>(
                                                     f => f.QualificationStatus == string.Empty &&
                                                          f.QualificationLevel == "3")),
                                            Times.Once);
    }
}
