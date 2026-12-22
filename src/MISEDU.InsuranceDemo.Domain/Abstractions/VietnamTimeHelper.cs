namespace MISEDU.InsuranceDemo.Domain.Abstractions;

/// <summary>
/// Tiện ích tập trung cung cấp thời gian theo múi giờ Việt Nam (UTC+7).
/// Dùng thống nhất cho toàn bộ createdAt, updatedAt, deletedAt và tính toán số tháng bảo hiểm.
/// </summary>
public static class VietnamTimeHelper
{
    public static DateTime Now() =>
        DateTime.SpecifyKind(DateTime.UtcNow.AddHours(7), DateTimeKind.Unspecified);

    public static DateTime CurrentMonthStart()
    {
        var now = Now();
        return new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
    }

    public static DateTime NormalizeToMonthStart(DateTime value) =>
        new(value.Year, value.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
}
