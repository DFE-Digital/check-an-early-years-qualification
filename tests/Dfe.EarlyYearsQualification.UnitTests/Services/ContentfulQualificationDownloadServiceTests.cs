using System.Text;
using Contentful.Core;
using Contentful.Core.Models;
using Contentful.Core.Search;
using Dfe.EarlyYearsQualification.Content.Download;
using Dfe.EarlyYearsQualification.Content.Entities;
using Dfe.EarlyYearsQualification.Content.Services;

namespace Dfe.EarlyYearsQualification.UnitTests.Services;

[TestClass]
public class ContentfulQualificationDownloadServiceTests
{
    [TestMethod]
    public async Task GetEyqlDataForDownload_DownloadGeneratorReturnsNull_ReturnsNull()
    {
        var clientMock = new Mock<IContentfulClient>();
        var downloadGeneratorMock = new Mock<IDownloadGenerator>();
        var loggerMock = new Mock<ILogger<ContentfulQualificationDownloadService>>();
        var service = new ContentfulQualificationDownloadService(clientMock.Object,
                                                                 downloadGeneratorMock.Object,
                                                                 loggerMock.Object);
        
        clientMock.Setup(client => client.GetEntries(It.IsAny<QueryBuilder<Qualification>>(),
                                                      It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new ContentfulCollection<Qualification>
                    {
                        Items = [new Qualification("qualification-id", "Qualification", "Awarding organisation", 3)]
                    });
        
        downloadGeneratorMock.Setup(x => x.GenerateQualificationListContent(It.IsAny<List<Qualification>>()))
                              .Returns(string.Empty);

        var result = await service.GetEyqlDataForDownload();
        
        result.Should().BeNull();
        loggerMock.VerifyWarning("No content found for the download.");
    }
    
    [TestMethod]
    public async Task GetEyqlDataForDownload_DownloadGeneratorReturnsString_ReturnsByteArray()
    {
        var clientMock = new Mock<IContentfulClient>();
        var downloadGeneratorMock = new Mock<IDownloadGenerator>();
        var loggerMock = new Mock<ILogger<ContentfulQualificationDownloadService>>();
        var service = new ContentfulQualificationDownloadService(clientMock.Object,
                                                                 downloadGeneratorMock.Object,
                                                                 loggerMock.Object);
        
        const string contentResult = "This is a test";
        clientMock.Setup(client => client.GetEntries(It.IsAny<QueryBuilder<Qualification>>(),
                                                      It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new ContentfulCollection<Qualification>
                                 {
                                     Items = [new Qualification("qualification-id", "Qualification", "Awarding organisation", 3)]
                                 });
        
        downloadGeneratorMock.Setup(x => x.GenerateQualificationListContent(It.IsAny<List<Qualification>>()))
                              .Returns(contentResult);

        var expectedByteArray = Encoding.UTF8.GetBytes(contentResult);
        
        var result = await service.GetEyqlDataForDownload();
        
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedByteArray);
    }

    [TestMethod]
    public async Task GetEyqlDataForInternalDownload_DownloadGeneratorReturnsNull_ReturnsNull()
    {
        var clientMock = new Mock<IContentfulClient>();
        var downloadGeneratorMock = new Mock<IDownloadGenerator>();
        var loggerMock = new Mock<ILogger<ContentfulQualificationDownloadService>>();
        var service = new ContentfulQualificationDownloadService(clientMock.Object,
                                                                 downloadGeneratorMock.Object,
                                                                 loggerMock.Object);
        
        clientMock.Setup(client => client.GetEntries(It.IsAny<QueryBuilder<Qualification>>(),
                                                      It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new ContentfulCollection<Qualification>
                    {
                        Items = [new Qualification("qualification-id", "Qualification", "Awarding organisation", 3)]
                    });
        
        downloadGeneratorMock.Setup(x => x.GenerateInternalQualificationListContent(It.IsAny<List<Qualification>>()))
                              .Returns(string.Empty);

        var result = await service.GetEyqlDataForInternalDownload();
        
        result.Should().BeNull();
        loggerMock.VerifyWarning("No content found for internal download.");
    }
    
    [TestMethod]
    public async Task GetEyqlDataForInternalDownload_DownloadGeneratorReturnsString_ReturnsByteArray()
    {
        var clientMock = new Mock<IContentfulClient>();
        var downloadGeneratorMock = new Mock<IDownloadGenerator>();
        var loggerMock = new Mock<ILogger<ContentfulQualificationDownloadService>>();
        var service = new ContentfulQualificationDownloadService(clientMock.Object,
                                                                 downloadGeneratorMock.Object,
                                                                 loggerMock.Object);
        
        const string contentResult = "This is a test";
        clientMock.Setup(client => client.GetEntries(It.IsAny<QueryBuilder<Qualification>>(),
                                                      It.IsAny<CancellationToken>()))
                   .ReturnsAsync(new ContentfulCollection<Qualification>
                                 {
                                     Items = [new Qualification("qualification-id", "Qualification", "Awarding organisation", 3)]
                                 });
        
        downloadGeneratorMock.Setup(x => x.GenerateInternalQualificationListContent(It.IsAny<List<Qualification>>()))
                              .Returns(contentResult);

        var expectedByteArray = Encoding.UTF8.GetBytes(contentResult);
        
        var result = await service.GetEyqlDataForInternalDownload();
        
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedByteArray);
    }
}