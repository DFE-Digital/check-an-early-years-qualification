using Contentful.Core.Models;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.RichTextParsing.Renderers;
using Dfe.EarlyYearsQualification.Mock.Helpers;

namespace Dfe.EarlyYearsQualification.UnitTests.RichTextParsing.Renderers;

[TestClass]
public class EmbeddedParagraphRendererTests
{
    [TestMethod]
    public void EmbeddedParagraphRenderer_EmptyContent_DoesNotSupport()
    {
        var content = new EntryStructure();

        new EmbeddedParagraphRenderer().SupportsContent(content).Should().BeFalse();
    }

    [TestMethod]
    public void EmbeddedParagraphRenderer_DataTargetIsNull_DoesNotSupport()
    {
        var content = new EntryStructure { Data = new EntryStructureData { Target = null } };

        new EmbeddedParagraphRenderer().SupportsContent(content).Should().BeFalse();
    }

    [TestMethod]
    public void EmbeddedParagraphRenderer_DataTargetIsNotCustomNode_DoesNotSupport()
    {
        var content = new EntryStructure { Data = new EntryStructureData { Target = new Text() } };

        new EmbeddedParagraphRenderer().SupportsContent(content).Should().BeFalse();
    }

    [TestMethod]
    public void EmbeddedParagraphRenderer_DataTargetIsEmptyCustomNode_NotSupported()
    {
        var content = new EntryStructure
                      {
                          Data = new EntryStructureData
                                 {
                                     Target = new CustomNode()
                                 }
                      };

        new EmbeddedParagraphRenderer().SupportsContent(content).Should().BeFalse();
    }

    [TestMethod]
    public void EmbeddedParagraphRenderer_DataTargetIsEmbeddedParagraph_IsSupported()
    {
        var embeddedParagraph = new EmbeddedParagraph();

        var content = new EntryStructure
                      {
                          Data = new EntryStructureData
                                 {
                                     Target = embeddedParagraph
                                 }
                      };

        new EmbeddedParagraphRenderer().SupportsContent(content).Should().BeTrue();
    }

    [TestMethod]
    public void EmbeddedParagraphRenderer_DataTargetIsNotEmbeddedParagraph_IsNotSupported()
    {
        var embeddedParagraph = new EmbeddedParagraph();

        var content = new Heading1();

        new EmbeddedParagraphRenderer().SupportsContent(content).Should().BeFalse();
    }

    [TestMethod]
    public async Task EmbeddedParagraphRenderer_RendersContent()
    {
        var embeddedParagraph = new EmbeddedParagraph
                                {
                                    Content = ContentfulContentHelper.Paragraph("Test Content")
                                };

        var content = new EntryStructure
                      {
                          Data = new EntryStructureData
                                 {
                                     Target = embeddedParagraph
                                 }
                      };

        var renderer = new EmbeddedParagraphRenderer();

        var result = await renderer.RenderAsync(content);

        result.Should().Be("<p class=\"govuk-body\">Test Content</p>");
    }

    [TestMethod]
    public async Task EmbeddedParagraphRenderer_WithHeadingAndId_RendersAnchoredHeadingBeforeContent()
    {
        var content = ContentfulContentHelper.EmbeddedParagraphWithHeading(" Test Heading ", " test-id ", "Test Content");

        var result = await new EmbeddedParagraphRenderer().RenderAsync(content);

        result.Should()
              .Be("<h2 class=\"govuk-heading-l\" id=\"test-id\">Test Heading</h2><p class=\"govuk-body\">Test Content</p>");
    }

    [TestMethod]
    public async Task EmbeddedParagraphRenderer_WithHeadingAndId_HtmlEncodesHeadingAndId()
    {
        var content = ContentfulContentHelper.EmbeddedParagraphWithHeading("<script>alert(1)</script>",
                                                                           "\"><img src=x>",
                                                                           "Test Content");

        var result = await new EmbeddedParagraphRenderer().RenderAsync(content);

        result.Should().StartWith("<h2 class=\"govuk-heading-l\" id=\"&quot;&gt;&lt;img src=x&gt;\">" +
                                  "&lt;script&gt;alert(1)&lt;/script&gt;</h2>");
        result.Should().NotContain("<script>");
    }

    [TestMethod]
    [DataRow(null, "test-id")]
    [DataRow("", "test-id")]
    [DataRow("Test Heading", null)]
    [DataRow("Test Heading", " ")]
    public async Task EmbeddedParagraphRenderer_MissingHeadingOrId_RendersContentOnly(string? heading, string? headingId)
    {
        var embeddedParagraph = new EmbeddedParagraph
                                {
                                    Heading = heading,
                                    HeadingId = headingId,
                                    Content = ContentfulContentHelper.Paragraph("Test Content")
                                };

        var content = new EntryStructure { Data = new EntryStructureData { Target = embeddedParagraph } };

        var result = await new EmbeddedParagraphRenderer().RenderAsync(content);

        result.Should().Be("<p class=\"govuk-body\">Test Content</p>");
    }

    [TestMethod]
    public async Task EmbeddedParagraphRenderer_NullContent_RendersEmptyString()
    {
        var content = new EntryStructure
                      {
                          Data = new EntryStructureData { Target = new EmbeddedParagraph { Content = null } }
                      };

        var result = await new EmbeddedParagraphRenderer().RenderAsync(content);

        result.Should().BeEmpty();
    }

    [TestMethod]
    public async Task EmbeddedParagraphRenderer_NullContentWithHeading_RendersHeadingOnly()
    {
        var content = new EntryStructure
                      {
                          Data = new EntryStructureData
                                 {
                                     Target = new EmbeddedParagraph
                                              {
                                                  Heading = "Test Heading",
                                                  HeadingId = "test-id",
                                                  Content = null
                                              }
                                 }
                      };

        var result = await new EmbeddedParagraphRenderer().RenderAsync(content);

        result.Should().Be("<h2 class=\"govuk-heading-l\" id=\"test-id\">Test Heading</h2>");
    }
}