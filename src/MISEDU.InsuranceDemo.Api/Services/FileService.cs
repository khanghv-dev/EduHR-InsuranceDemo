using System.Text.RegularExpressions;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Application.Services;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Api.Services;

/// <summary>
/// Triển khai dịch vụ lưu trữ tệp minh chứng Base64 an toàn vào thư mục wwwroot/uploads.
/// Đảm bảo tên tệp duy nhất theo timestamp UTC+7 + GUID, tuyệt đối không ghi đè 2 tệp mẫu giả lập.
/// </summary>
public sealed partial class FileService : IFileService
{
    private static readonly HashSet<string> ProtectedSeedFiles = new(StringComparer.OrdinalIgnoreCase)
    {
        "minh-chung-bhxh-mau.svg",
        "minh-chung-bhyt-mau.svg"
    };

    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<FileService> _logger;

    public FileService(IWebHostEnvironment environment, ILogger<FileService> logger)
    {
        _environment = environment;
        _logger = logger;
    }

    public async Task<string> SaveBase64FileAsync(
        string base64Content,
        string originalFileName,
        string subFolder = "evidences",
        CancellationToken cancellationToken = default)
    {
        var (fileBytes, safeExtension) = Base64FileHelper.ParseAndValidate(base64Content, originalFileName);

        var safeSubFolder = SanitizeSegment(string.IsNullOrWhiteSpace(subFolder) ? "evidences" : subFolder);
        var uploadsRoot = GetSafeUploadsRoot();
        var targetDirectory = Path.GetFullPath(Path.Combine(uploadsRoot, safeSubFolder));

        if (!targetDirectory.StartsWith(uploadsRoot, StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainValidationException(
                "Đường dẫn thư mục lưu trữ tệp không hợp lệ.",
                errorCode: "INVALID_PROOF_FILE");
        }

        Directory.CreateDirectory(targetDirectory);

        var vnNow = VietnamTimeHelper.Now();
        var storedFileName = $"{vnNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}{safeExtension}";
        var fullFilePath = Path.Combine(targetDirectory, storedFileName);

        await File.WriteAllBytesAsync(fullFilePath, fileBytes, cancellationToken);

        var relativeUrl = $"/uploads/{safeSubFolder}/{storedFileName}";
        _logger.LogInformation("Đã lưu tệp minh chứng thành công tại {RelativeUrl}", relativeUrl);

        return relativeUrl;
    }

    public Task<bool> DeleteFileAsync(string? relativeFilePath, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(relativeFilePath))
        {
            return Task.FromResult(false);
        }

        var fileName = Path.GetFileName(relativeFilePath);
        if (ProtectedSeedFiles.Contains(fileName))
        {
            return Task.FromResult(false);
        }

        var normalizedRelative = relativeFilePath.TrimStart('/', '\\');
        if (!normalizedRelative.StartsWith("uploads", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(false);
        }

        var webRoot = GetWebRootPath();
        var uploadsRoot = GetSafeUploadsRoot();
        var fullPath = Path.GetFullPath(Path.Combine(webRoot, normalizedRelative));

        if (!fullPath.StartsWith(uploadsRoot, StringComparison.OrdinalIgnoreCase) || !File.Exists(fullPath))
        {
            return Task.FromResult(false);
        }

        File.Delete(fullPath);
        _logger.LogInformation("Đã xóa tệp minh chứng tại {RelativePath}", relativeFilePath);
        return Task.FromResult(true);
    }

    private string GetWebRootPath()
    {
        var webRoot = _environment.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
        {
            webRoot = Path.Combine(_environment.ContentRootPath, "wwwroot");
        }

        Directory.CreateDirectory(webRoot);
        return Path.GetFullPath(webRoot);
    }

    private string GetSafeUploadsRoot()
    {
        var uploadsRoot = Path.GetFullPath(Path.Combine(GetWebRootPath(), "uploads"));
        Directory.CreateDirectory(uploadsRoot);
        return uploadsRoot;
    }

    private static string SanitizeSegment(string segment)
    {
        var cleaned = SafeSegmentRegex().Replace(segment.Trim(), "-").Trim('-');
        return string.IsNullOrWhiteSpace(cleaned) ? "evidences" : cleaned.ToLowerInvariant();
    }

    [GeneratedRegex(@"[^a-zA-Z0-9_-]")]
    private static partial Regex SafeSegmentRegex();
}
