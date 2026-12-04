using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.RichTextParsing;
using Dfe.EarlyYearsQualification.Web.Constants;
using Dfe.EarlyYearsQualification.Web.Mappers.Interfaces;
using Dfe.EarlyYearsQualification.Web.Models.Content;

namespace Dfe.EarlyYearsQualification.Web.Mappers;

public class StaticPageMapper(IGovUkContentParser contentParser) : IStaticPageMapper
{
    public async Task<StaticPageModel> Map(StaticPage page)
    {
        var bodyHtml = await contentParser.ToHtml(page.Body);

        return new StaticPageModel
               {
                   Heading = page.Heading,
                   BodyContent = bodyHtml,
                   BackButton = NavigationLinkMapper.Map(page.BackButton),
                   OpenGraphData = OpenGraphDataMapper.Map(page.OpenGraph),
                   IsIndexable = page.IsIndexable,
                   BackToTopButton = BackToTopButtonMapper.Map(page.BackToTopButton),
                   ContentsList = page.ShowContentsList ? ContentsListMapper.Map(page.Body) : [],
                   InsetTextContent = await MapInsetText(page.InsetText)
               };
    }

    public async Task<QualificationNotOnListPageModel> Map(CannotFindQualificationPage cannotFindQualificationPage)
    {
        var bodyHtml = await contentParser.ToHtml(cannotFindQualificationPage.Body);

        return new QualificationNotOnListPageModel
               {
                   Heading = cannotFindQualificationPage.Heading,
                   BodyContent = bodyHtml,
                   BackButton = NavigationLinkMapper.Map(cannotFindQualificationPage.BackButton),
                   BackToTopButton = BackToTopButtonMapper.Map(cannotFindQualificationPage.BackToTopButton),
                   UserType = cannotFindQualificationPage.IsPractitionerSpecificPage? UserTypes.Practitioner: UserTypes.Manager,
                   ContentsList = cannotFindQualificationPage.ShowContentsList
                                      ? ContentsListMapper.Map(cannotFindQualificationPage.Body)
                                      : [],
                   InsetTextContent = await MapInsetText(cannotFindQualificationPage.InsetText)
               };
    }

    private async Task<string> MapInsetText(GovUkInsetTextModel? insetText)
    {
        if (insetText?.Content is null || insetText.Content.Content.Count == 0)
        {
            return string.Empty;
        }

        return await contentParser.ToHtml(insetText.Content);
    }
}