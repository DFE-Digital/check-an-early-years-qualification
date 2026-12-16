namespace Dfe.EarlyYearsQualification.Content.Services.Interfaces;

public interface IQualificationDownloadService
{
    Task<byte[]?> GetEyqlDataForDownload();

    Task<byte[]?> GetEyqlDataForInternalDownload();
}