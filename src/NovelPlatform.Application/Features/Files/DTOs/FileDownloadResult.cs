namespace NovelPlatform.Application.Features.Files.DTOs
{
    public record FileDownloadResult(byte[] Data, string ContentType, string FileName);
}
