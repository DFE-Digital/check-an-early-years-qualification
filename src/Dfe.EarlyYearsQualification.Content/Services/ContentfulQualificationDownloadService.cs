using System.Text;
using Contentful.Core;
using Contentful.Core.Models;
using Contentful.Core.Search;
using Dfe.EarlyYearsQualification.Content.Constants;
using Dfe.EarlyYearsQualification.Content.Download;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Dfe.EarlyYearsQualification.Content.Services;

public class ContentfulQualificationDownloadService(
    // To avoid the redis cache use custom implementation without the delegation handler
    [FromKeyedServices(Clients.ContentfulDeliveryClientNoCache)]IContentfulClient client,
    IDownloadGenerator downloadGenerator,
    ILogger<ContentfulQualificationDownloadService> logger) : IQualificationDownloadService
{
    
    public async Task<byte[]?> GetEyqlDataForDownload()
    {
        var allQualifications = await GetAllQualifications();

        // generate csv
        var content = downloadGenerator.GenerateQualificationListContent(allQualifications.ToList());
        if (string.IsNullOrEmpty(content))
        {
            logger.LogWarning("No content found for the download.");
            return null;
        }
        
        return Encoding.UTF8.GetBytes(content);
    }

    public async Task<byte[]?> GetEyqlDataForInternalDownload()
    {
        var allQualifications = await GetAllQualifications();

        // generate csv
        var content = downloadGenerator.GenerateInternalQualificationListContent(allQualifications.ToList());
        if (string.IsNullOrEmpty(content))
        {
            logger.LogWarning("No content found for internal download.");
            return null;
        }

        return Encoding.UTF8.GetBytes(content);
    }

    private async Task<ContentfulCollection<Qualification>> GetAllQualifications()
    {
        var queryBuilder = QueryBuilder<Qualification>.New.ContentTypeIs(ContentTypes.Qualification).Include(2).Limit(1000);
        var allQualifications = await client.GetEntries(queryBuilder);
        return allQualifications;
    }
}