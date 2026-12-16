using System.Net;
using Contentful.Core.Models;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.RichTextParsing.Helpers;

namespace Dfe.EarlyYearsQualification.Content.RichTextParsing.Renderers;

public class EmbeddedParagraphRenderer : IContentRenderer
{
    public int Order { get; set; }

    public bool SupportsContent(IContent content)
    {
        if (content is not EntryStructure entryStructure)
        {
            return false;
        }

        return entryStructure.Data?.Target is EmbeddedParagraph;
    }

    public async Task<string> RenderAsync(IContent content)
    {
        var model = (content as EntryStructure)!.Data.Target as EmbeddedParagraph;

        var body = model!.Content is null ? string.Empty : await NestedContentHelper.Render(model.Content.Content);

        if (!model.HasAnchoredHeading)
        {
            return body;
        }

        var id = WebUtility.HtmlEncode(model.HeadingId!.Trim());
        var heading = WebUtility.HtmlEncode(model.Heading!.Trim());

        return $"<h2 class=\"govuk-heading-l\" id=\"{id}\">{heading}</h2>{body}";
    }
}
