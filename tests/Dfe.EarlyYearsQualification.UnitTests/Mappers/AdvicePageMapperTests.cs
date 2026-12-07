using Contentful.Core.Models;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.RichTextParsing;
using Dfe.EarlyYearsQualification.Mock.Helpers;
using Dfe.EarlyYearsQualification.Web.Constants;
using Dfe.EarlyYearsQualification.Web.Mappers;
using File = Contentful.Core.Models.File;

namespace Dfe.EarlyYearsQualification.UnitTests.Mappers;

[TestClass]
public class AdvicePageMapperTests
{
    [TestMethod]
    public async Task Map_PassInAdvicePage_ReturnsModel()
    {
        const string body = "This is the body";
        var advicePage = new StaticPage
                         {
                             Heading = "This is the heading",
                             Body = ContentfulContentHelper.Paragraph(body),
                             BackButton = new NavigationLink
                                          {
                                              DisplayText = "Back",
                                              OpenInNewTab = true,
                                              Href = "/"
                                          },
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
                         };

        var mockContentParser = new Mock<IGovUkContentParser>();
        mockContentParser.Setup(x => x.ToHtml(It.Is<Document>(d => d == advicePage.Body))).ReturnsAsync(body);
        var mapper = new StaticPageMapper(mockContentParser.Object);
        var result = await mapper.Map(advicePage);

        result.Should().NotBeNull();
        result.Heading.Should().BeSameAs(advicePage.Heading);
        result.BodyContent.Should().BeSameAs(body);
        result.BackButton.Should().BeEquivalentTo(advicePage.BackButton, options => options.Excluding(x => x.Sys));
        result.OpenGraphData.Should().NotBeNull();
        result.OpenGraphData!.Title.Should().Be(advicePage.OpenGraph.Title);
        result.OpenGraphData.Description.Should().Be(advicePage.OpenGraph.Description);
        result.OpenGraphData.Domain.Should().Be(advicePage.OpenGraph.Domain);
        result.OpenGraphData.ImageUrl.Should().Be(advicePage.OpenGraph.Image!.File.Url);
    }

    [TestMethod]
    public async Task Map_PassInAdvicePageWithoutOpenGraphData_ReturnsModelWithNullOpenGraphData()
    {
        const string body = "This is the body";
        var advicePage = new StaticPage
                         {
                             Heading = "This is the heading",
                             Body = ContentfulContentHelper.Paragraph(body),
                             BackButton = new NavigationLink
                                          {
                                              DisplayText = "Back",
                                              OpenInNewTab = true,
                                              Href = "/"
                                          }
                         };

        var mockContentParser = new Mock<IGovUkContentParser>();
        mockContentParser.Setup(x => x.ToHtml(It.Is<Document>(d => d == advicePage.Body))).ReturnsAsync(body);
        var mapper = new StaticPageMapper(mockContentParser.Object);
        var result = await mapper.Map(advicePage);

        result.OpenGraphData.Should().BeNull();
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task Map_PassInAdvicePage_MapsIsIndexable(bool isIndexable)
    {
        var advicePage = new StaticPage
                         {
                             Heading = "This is the heading",
                             Body = ContentfulContentHelper.Paragraph("This is the body"),
                             IsIndexable = isIndexable
                         };

        var mockContentParser = new Mock<IGovUkContentParser>();
        var mapper = new StaticPageMapper(mockContentParser.Object);
        var result = await mapper.Map(advicePage);

        result.IsIndexable.Should().Be(isIndexable);
    }

    [TestMethod]
    [DataRow(true, UserTypes.Practitioner)]
    [DataRow(false, UserTypes.Manager)]
    public async Task Map_PassInCannotFindQualificationPage_ReturnsModel(bool isPractitionerPage, string  expectedUserType)
    {
        const string body = "This is the body";
        var cannotFindQualificationPage = new CannotFindQualificationPage
                                          {
                                              Heading = "This is the heading",
                                              Body = ContentfulContentHelper.Paragraph(body),
                                              BackButton = new NavigationLink
                                                           {
                                                               DisplayText = "Back",
                                                               OpenInNewTab = true,
                                                               Href = "/"
                                                           },
                                              IsPractitionerSpecificPage = isPractitionerPage
                                          };

        var mockContentParser = new Mock<IGovUkContentParser>();
        mockContentParser.Setup(x => x.ToHtml(It.Is<Document>(d => d == cannotFindQualificationPage.Body))).ReturnsAsync(body);
        var mapper = new StaticPageMapper(mockContentParser.Object);
        var result = await mapper.Map(cannotFindQualificationPage);

        result.Should().NotBeNull();
        result.Heading.Should().BeSameAs(cannotFindQualificationPage.Heading);
        result.BodyContent.Should().BeSameAs(body);
        result.BackButton.Should()
              .BeEquivalentTo(cannotFindQualificationPage.BackButton, options => options.Excluding(x => x.Sys));
        result.UserType.Should().Be(expectedUserType);
    }

    [TestMethod]
    public async Task Map_StaticPageWithBackToTopButton_MapsText()
    {
        var page = new StaticPage
                   {
                       Heading = "Heading",
                       Body = ContentfulContentHelper.Paragraph("Body"),
                       BackToTopButton = new BackToTopButton { Text = "Back to top text" }
                   };
        var mockContentParser = new Mock<IGovUkContentParser>();
        var mapper = new StaticPageMapper(mockContentParser.Object);

        var result = await mapper.Map(page);

        result.BackToTopButton.Should().NotBeNull();
        result.BackToTopButton!.Text.Should().Be("Back to top text");
    }

    [TestMethod]
    public async Task Map_StaticPageWithoutBackToTopButton_MapsToNull()
    {
        var page = new StaticPage
                   {
                       Heading = "Heading",
                       Body = ContentfulContentHelper.Paragraph("Body")
                   };
        var mockContentParser = new Mock<IGovUkContentParser>();
        var mapper = new StaticPageMapper(mockContentParser.Object);

        var result = await mapper.Map(page);

        result.BackToTopButton.Should().BeNull();
    }

    [TestMethod]
    public async Task Map_CannotFindQualificationPageWithBackToTopButton_MapsText()
    {
        var page = new CannotFindQualificationPage
                   {
                       Heading = "Heading",
                       Body = ContentfulContentHelper.Paragraph("Body"),
                       BackToTopButton = new BackToTopButton { Text = "Back to top text" }
                   };
        var mockContentParser = new Mock<IGovUkContentParser>();
        var mapper = new StaticPageMapper(mockContentParser.Object);

        var result = await mapper.Map(page);

        result.BackToTopButton.Should().NotBeNull();
        result.BackToTopButton!.Text.Should().Be("Back to top text");
    }

    private static Document BodyWithAnchoredHeadings()
    {
        return new Document
               {
                   Content =
                   [
                       ContentfulContentHelper.EmbeddedParagraphWithHeading("First heading", "first", "Body 1"),
                       ContentfulContentHelper.EmbeddedParagraphWithHeading("Second heading", "second", "Body 2")
                   ]
               };
    }

    [TestMethod]
    public async Task Map_StaticPageWithShowContentsList_MapsContentsList()
    {
        var page = new StaticPage
                   {
                       Heading = "Heading",
                       Body = BodyWithAnchoredHeadings(),
                       ShowContentsList = true
                   };
        var mapper = new StaticPageMapper(new Mock<IGovUkContentParser>().Object);

        var result = await mapper.Map(page);

        result.ContentsList.Select(x => (x.Text, x.Id))
              .Should().Equal(("First heading", "first"), ("Second heading", "second"));
    }

    [TestMethod]
    public async Task Map_StaticPageWithoutShowContentsList_MapsEmptyContentsList()
    {
        var page = new StaticPage
                   {
                       Heading = "Heading",
                       Body = BodyWithAnchoredHeadings(),
                       ShowContentsList = false
                   };
        var mapper = new StaticPageMapper(new Mock<IGovUkContentParser>().Object);

        var result = await mapper.Map(page);

        result.ContentsList.Should().BeEmpty();
    }

    [TestMethod]
    public async Task Map_CannotFindQualificationPageWithShowContentsList_MapsContentsList()
    {
        var page = new CannotFindQualificationPage
                   {
                       Heading = "Heading",
                       Body = BodyWithAnchoredHeadings(),
                       ShowContentsList = true
                   };
        var mapper = new StaticPageMapper(new Mock<IGovUkContentParser>().Object);

        var result = await mapper.Map(page);

        result.ContentsList.Select(x => (x.Text, x.Id))
              .Should().Equal(("First heading", "first"), ("Second heading", "second"));
    }

    [TestMethod]
    public async Task Map_CannotFindQualificationPageWithoutShowContentsList_MapsEmptyContentsList()
    {
        var page = new CannotFindQualificationPage
                   {
                       Heading = "Heading",
                       Body = BodyWithAnchoredHeadings(),
                       ShowContentsList = false
                   };
        var mapper = new StaticPageMapper(new Mock<IGovUkContentParser>().Object);

        var result = await mapper.Map(page);

        result.ContentsList.Should().BeEmpty();
    }

    [TestMethod]
    public async Task Map_StaticPageWithInsetText_MapsInsetTextContent()
    {
        var insetDocument = ContentfulContentHelper.Paragraph("Inset text");
        var page = new StaticPage
                   {
                       Heading = "Heading",
                       InsetText = new GovUkInsetTextModel { Content = insetDocument }
                   };
        var mockContentParser = new Mock<IGovUkContentParser>();
        mockContentParser.Setup(x => x.ToHtml(It.Is<Document>(d => d == insetDocument)))
                         .ReturnsAsync("<p>Inset text</p>");
        var mapper = new StaticPageMapper(mockContentParser.Object);

        var result = await mapper.Map(page);

        result.InsetTextContent.Should().Be("<p>Inset text</p>");
    }

    [TestMethod]
    public async Task Map_StaticPageWithoutInsetText_MapsEmptyInsetTextContent()
    {
        var page = new StaticPage { Heading = "Heading" };
        var mockContentParser = new Mock<IGovUkContentParser>();
        var mapper = new StaticPageMapper(mockContentParser.Object);

        var result = await mapper.Map(page);

        result.InsetTextContent.Should().BeEmpty();
        mockContentParser.Verify(x => x.ToHtml(It.Is<Document>(d => d != null)), Times.Never);
    }

    [TestMethod]
    public async Task Map_StaticPageWithEmptyInsetText_MapsEmptyInsetTextContent()
    {
        var page = new StaticPage
                   {
                       Heading = "Heading",
                       InsetText = new GovUkInsetTextModel { Content = new Document { Content = [] } }
                   };
        var mapper = new StaticPageMapper(new Mock<IGovUkContentParser>().Object);

        var result = await mapper.Map(page);

        result.InsetTextContent.Should().BeEmpty();
    }

    [TestMethod]
    public async Task Map_CannotFindQualificationPageWithInsetText_MapsInsetTextContent()
    {
        var insetDocument = ContentfulContentHelper.Paragraph("Inset text");
        var page = new CannotFindQualificationPage
                   {
                       Heading = "Heading",
                       InsetText = new GovUkInsetTextModel { Content = insetDocument }
                   };
        var mockContentParser = new Mock<IGovUkContentParser>();
        mockContentParser.Setup(x => x.ToHtml(It.Is<Document>(d => d == insetDocument)))
                         .ReturnsAsync("<p>Inset text</p>");
        var mapper = new StaticPageMapper(mockContentParser.Object);

        var result = await mapper.Map(page);

        result.InsetTextContent.Should().Be("<p>Inset text</p>");
    }

    [TestMethod]
    public async Task Map_CannotFindQualificationPageWithoutInsetText_MapsEmptyInsetTextContent()
    {
        var page = new CannotFindQualificationPage { Heading = "Heading" };
        var mapper = new StaticPageMapper(new Mock<IGovUkContentParser>().Object);

        var result = await mapper.Map(page);

        result.InsetTextContent.Should().BeEmpty();
    }
}
