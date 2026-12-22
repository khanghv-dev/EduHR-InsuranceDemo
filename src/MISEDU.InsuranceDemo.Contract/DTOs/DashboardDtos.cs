namespace MISEDU.InsuranceDemo.Contract.DTOs;

/// <summary>
/// DTO tổng hợp số liệu thống kê cho màn hình Dashboard Quản lý Bảo hiểm.
/// </summary>
public sealed class DashboardSummaryDto
{
    public int TotalActiveEmployees { get; init; }
    public int ActiveSocialInsuranceCount { get; init; }
    public int ActiveHealthInsuranceCount { get; init; }

    public decimal MonthlySocialInsuranceEmployeeContribution { get; init; }
    public decimal MonthlySocialInsuranceEmployerContribution { get; init; }
    public decimal MonthlySocialInsuranceFund { get; init; }

    public decimal MonthlyHealthInsuranceEmployeeContribution { get; init; }
    public decimal MonthlyHealthInsuranceEmployerContribution { get; init; }
    public decimal MonthlyHealthInsuranceFund { get; init; }

    public decimal TotalMonthlyEmployeeContribution { get; init; }
    public decimal TotalMonthlyEmployerContribution { get; init; }
    public decimal TotalMonthlyInsuranceFund { get; init; }

    public IReadOnlyList<RecentInsuranceActivityDto> RecentActivities { get; init; } =
        Array.Empty<RecentInsuranceActivityDto>();
}

/// <summary>
/// DTO tóm tắt 5 bản ghi bảo hiểm được tạo/cập nhật gần nhất trên Dashboard.
/// </summary>
public sealed record RecentInsuranceActivityDto(
    int Id,
    string InsuranceType,
    int EmployeeId,
    string EmployeeCode,
    string EmployeeFullName,
    string UnitName,
    DateTime FromMonth,
    DateTime? ToMonth,
    string PeriodDisplay,
    decimal BaseSalary,
    decimal TotalMonthlyContribution,
    string? ProofFilePath,
    int IsActived,
    DateTime LastModifiedAt);
