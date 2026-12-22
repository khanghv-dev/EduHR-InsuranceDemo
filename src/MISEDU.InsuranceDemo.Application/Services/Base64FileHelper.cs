using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Services;

/// <summary>
/// Tiện ích hỗ trợ tách và kiểm tra định dạng tệp minh chứng Base64 an toàn.
/// Chỉ cho phép (.png, .jpg, .jpeg, .svg, .pdf) và dung lượng tối đa 5MB.
/// </summary>
public static class Base64FileHelper
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".jpg", ".jpeg", ".svg", ".pdf"
    };

    public const int MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public static (byte[] Bytes, string SafeExtension) ParseAndValidate(string base64Content, string originalFileName)
    {
        if (string.IsNullOrWhiteSpace(base64Content))
        {
            throw new DomainValidationException(
                "Nội dung tệp minh chứng Base64 không được để trống.",
                errorCode: "INVALID_PROOF_FILE");
        }

        if (string.IsNullOrWhiteSpace(originalFileName))
        {
            throw new DomainValidationException(
                "Tên tệp minh chứng (proofFileName) không được để trống khi tải lên tệp Base64.",
                errorCode: "INVALID_PROOF_FILE");
        }

        var extension = Path.GetExtension(originalFileName.Trim());
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            throw new DomainValidationException(
                $"Định dạng tệp '{extension}' không được phép. Chỉ chấp nhận: .png, .jpg, .jpeg, .svg, .pdf.",
                errorCode: "INVALID_PROOF_FILE");
        }

        var rawBase64 = base64Content.Trim();
        var commaIndex = rawBase64.IndexOf(',');
        if (rawBase64.StartsWith("data:", StringComparison.OrdinalIgnoreCase) && commaIndex >= 0)
        {
            rawBase64 = rawBase64[(commaIndex + 1)..].Trim();
        }

        byte[] fileBytes;
        try
        {
            fileBytes = Convert.FromBase64String(rawBase64);
        }
        catch (FormatException)
        {
            throw new DomainValidationException(
                "Chuỗi Base64 của tệp minh chứng không đúng định dạng.",
                errorCode: "INVALID_PROOF_FILE");
        }

        if (fileBytes.Length == 0)
        {
            throw new DomainValidationException(
                "Tệp minh chứng tải lên bị rỗng (0 byte).",
                errorCode: "INVALID_PROOF_FILE");
        }

        if (fileBytes.Length > MaxFileSizeBytes)
        {
            throw new DomainValidationException(
                "Dung lượng tệp minh chứng vượt quá giới hạn cho phép tối đa 5MB.",
                errorCode: "FILE_SIZE_EXCEEDED");
        }

        return (fileBytes, extension.ToLowerInvariant());
    }
}
