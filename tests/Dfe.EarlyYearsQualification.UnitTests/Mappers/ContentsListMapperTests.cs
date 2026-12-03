using Contentful.Core.Models;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Mock.Helpers;
using Dfe.EarlyYearsQualification.Web.Mappers;

namespace Dfe.EarlyYearsQualification.UnitTests.Mappers;

[TestClass]
public class ContentsListMapperTests
{
    [TestMethod]
    public void Map_NullBody_ReturnsEmptyList()
    {
        ContentsListMapper.Map(null).Should().BeEmpty();
    }

    [TestMethod]
    public void Map_BodyWithNullContent_ReturnsEmptyList()
    {
        ContentsListMapper.Map(new Document { Content = null }).Should().BeEmpty();
    }

    [TestMethod]
    public void Map_BodyWithNoEmbeddedParagraphs_ReturnsEmptyList()
    {
        ContentsListMapper.Map(ContentfulContentHelper.Paragraph("Just a paragraph")).Should().BeEmpty();
    }

    [TestMethod]
    public void Map_BodyWithAnchoredEmbeddedParagraphs_ReturnsItemsInOrder()
    {
        var body = new Document
                   {
                       Content =
                       [
                           ContentfulContentHelper.EmbeddedParagraphWithHeading("First heading", "first", "Body 1"),
                           new Paragraph { Content = [new Text { Value = "In between" }] },
                           ContentfulContentHelper.EmbeddedParagraphWithHeading("Second heading", "second", "Body 2")
                       ]
                   };

        var result = ContentsListMapper.Map(body);

        result.Should().HaveCount(2);
        result[0].Text.Should().Be("First heading");
        result[0].Id.Should().Be("first");
        result[1].Text.Should().Be("Second heading");
        result[1].Id.Should().Be("second");
    }

    [TestMethod]
    public void Map_HeadingAndIdWithWhitespace_AreTrimmed()
    {
        var body = new Document
                   {
                       Content =
                       [
                           ContentfulContentHelper.EmbeddedParagraphWithHeading("  Heading  ", "  heading-id  ", "Body")
                       ]
                   };

        var result = ContentsListMapper.Map(body);

        result.Should().ContainSingle();
        result[0].Text.Should().Be("Heading");
        result[0].Id.Should().Be("heading-id");
    }

    [TestMethod]
    [DataRow(null, "id")]
    [DataRow("", "id")]
    [DataRow("   ", "id")]
    [DataRow("Heading", null)]
    [DataRow("Heading", "")]
    [DataRow("Heading", "   ")]
    public void Map_EmbeddedParagraphWithoutHeadingOrId_IsSkipped(string? heading, string? headingId)
    {
        var body = new Document
                   {
                       Content =
                       [
                           new EntryStructure
                           {
                               Data = new EntryStructureData
                                      {
                                          Target = new EmbeddedParagraph { Heading = heading, HeadingId = headingId }
                                      }
                           }
                       ]
                   };

        ContentsListMapper.Map(body).Should().BeEmpty();
    }

    [TestMethod]
    public void Map_DuplicateIds_OnlyFirstIsKept()
    {
        var body = new Document
                   {
                       Content =
                       [
                           ContentfulContentHelper.EmbeddedParagraphWithHeading("First", "same-id", "Body 1"),
                           ContentfulContentHelper.EmbeddedParagraphWithHeading("Second", "same-id", "Body 2")
                       ]
                   };

        var result = ContentsListMapper.Map(body);

        result.Should().ContainSingle();
        result[0].Text.Should().Be("First");
    }

    [TestMethod]
    public void Map_EntryStructuresThatAreNotEmbeddedParagraphs_AreSkipped()
    {
        var body = new Document
                   {
                       Content =
                       [
                           new EntryStructure { Data = null! },
                           new EntryStructure { Data = new EntryStructureData { Target = null } },
                           new EntryStructure { Data = new EntryStructureData { Target = new CustomNode() } },
                           ContentfulContentHelper.EmbeddedParagraphWithHeading("Heading", "heading", "Body")
                       ]
                   };

        var result = ContentsListMapper.Map(body);

        result.Should().ContainSingle().Which.Id.Should().Be("heading");
    }
}
