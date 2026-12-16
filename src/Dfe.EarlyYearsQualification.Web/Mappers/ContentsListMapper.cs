using Contentful.Core.Models;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Web.Models.Content;

namespace Dfe.EarlyYearsQualification.Web.Mappers;

public static class ContentsListMapper
{
    public static List<ContentsListItemModel> Map(Document? body)
    {
        if (body?.Content is null)
        {
            return [];
        }

        var seenIds = new HashSet<string>(StringComparer.Ordinal);

        return body.Content
                   .OfType<EntryStructure>()
                   .Select(entry => entry.Data?.Target as EmbeddedParagraph)
                   .Where(paragraph => paragraph is { HasAnchoredHeading: true })
                   .Select(paragraph => new ContentsListItemModel
                                        {
                                            Text = paragraph!.Heading!.Trim(),
                                            Id = paragraph.HeadingId!.Trim()
                                        })
                   .Where(item => seenIds.Add(item.Id))
                   .ToList();
    }
}
