using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Services;

/// <summary>
/// Dịch vụ nghiệp vụ dùng chung tính toán số tháng đóng, mức đóng BHXH/BHYT và kiểm tra trùng khoảng thời gian.
/// </summary>
public static class InsuranceCalculationService
{
    /// <summary>
    /// Mức lương cơ sở tham chiếu (2.340.000 VNĐ) dùng để quy đổi khi bản ghi lưu theo Hệ số (ValueType = 2).
    /// Khi ValueType = 1 (Số tiền VNĐ), giữ nguyên số tiền nhập vào.
    /// </summary>
    public const decimal BaseReferenceSalaryVnd = 2_340_000m;

    // Tỷ lệ đóng BHXH: Nhân sự 8%, Đơn vị 17.5%, Tổng 25.5%
    public const decimal BhxhEmployeeRate = 0.08m;
    public const decimal BhxhEmployerRate = 0.175m;

    // Tỷ lệ đóng BHYT: Nhân sự 1.5%, Đơn vị 3.0%, Tổng 4.5%
    public const decimal BhytEmployeeRate = 0.015m;
    public const decimal BhytEmployerRate = 0.03m;

    /// <summary>
    /// Tính tổng số tháng đóng bảo hiểm (bao gồm cả tháng đầu và tháng cuối).
    /// Nếu toMonth là null thì tính đến tháng hiện tại theo giờ Việt Nam (UTC+7).
    /// </summary>
    public static int CalculateTotalMonths(DateTime fromMonth, DateTime? toMonth)
    {
        var start = VietnamTimeHelper.NormalizeToMonthStart(fromMonth);
        var currentVnMonth = VietnamTimeHelper.CurrentMonthStart();

        var effectiveEnd = toMonth.HasValue
            ? VietnamTimeHelper.NormalizeToMonthStart(toMonth.Value)
            : (currentVnMonth < start ? start : currentVnMonth);

        var months = ((effectiveEnd.Year - start.Year) * 12) + (effectiveEnd.Month - start.Month) + 1;
        return Math.Max(1, months);
    }

    public static decimal ConvertToVnd(decimal value, int valueType)
    {
        if (value <= 0)
        {
            return 0m;
        }

        return valueType == 2
            ? Math.Round(value * BaseReferenceSalaryVnd, 0, MidpointRounding.AwayFromZero)
            : Math.Round(value, 0, MidpointRounding.AwayFromZero);
    }

    public static string FormatPeriod(DateTime fromMonth, DateTime? toMonth)
    {
        var startText = fromMonth.ToString("MM/yyyy");
        var endText = toMonth.HasValue ? toMonth.Value.ToString("MM/yyyy") : "Hiện tại";
        return $"{startText} - {endText}";
    }

    /// <summary>
    /// Kiểm tra trùng khoảng thời gian đóng bảo hiểm (bao gồm cả 2 đầu mút: newFrom &lt;= existingTo &amp;&amp; newTo &gt;= existingFrom).
    /// Nếu phát hiện trùng, ném DomainValidationException kèm mã lỗi INSURANCE_PERIOD_OVERLAP (HTTP 400).
    /// </summary>
    public static void EnsureNoPeriodOverlap(
        DateTime newFromMonth,
        DateTime? newToMonth,
        IEnumerable<(int Id, DateTime FromMonth, DateTime? ToMonth)> existingActivePeriods,
        int? excludeRecordId,
        string insuranceTypeLabel)
    {
        var newStart = VietnamTimeHelper.NormalizeToMonthStart(newFromMonth);
        var newEnd = newToMonth.HasValue
            ? VietnamTimeHelper.NormalizeToMonthStart(newToMonth.Value)
            : DateTime.MaxValue;

        foreach (var period in existingActivePeriods)
        {
            if (excludeRecordId.HasValue && period.Id == excludeRecordId.Value)
            {
                continue;
            }

            var existingStart = VietnamTimeHelper.NormalizeToMonthStart(period.FromMonth);
            var existingEnd = period.ToMonth.HasValue
                ? VietnamTimeHelper.NormalizeToMonthStart(period.ToMonth.Value)
                : DateTime.MaxValue;

            if (newStart <= existingEnd && newEnd >= existingStart)
            {
                var requestedRange = FormatPeriod(newStart, newToMonth);
                var conflictRange = FormatPeriod(existingStart, period.ToMonth);

                throw new DomainValidationException(
                    message: $"Giai đoạn đóng {insuranceTypeLabel} ({requestedRange}) bị trùng với quá trình đang hoạt động ({conflictRange}, mã bản ghi #{period.Id}) của nhân sự này.",
                    errorCode: "INSURANCE_PERIOD_OVERLAP");
            }
        }
    }

    public static InsuranceRecordDto MapSocialInsurance(
        HrEmployeeSocialInsurance entity,
        HrEmployee? employee = null)
    {
        var emp = employee ?? entity.Employee;
        var salaryAmount = ConvertToVnd(entity.SalaryValue, entity.SalaryValueType);
        var allowanceType = entity.AllowanceValueType ?? entity.SalaryValueType;
        var allowanceAmount = entity.AllowanceValue.HasValue
            ? ConvertToVnd(entity.AllowanceValue.Value, allowanceType)
            : 0m;

        var baseSalary = salaryAmount + allowanceAmount;
        var totalMonths = CalculateTotalMonths(entity.FromMonth, entity.ToMonth);

        var employeeContribution = Math.Round(baseSalary * BhxhEmployeeRate, 0, MidpointRounding.AwayFromZero);
        var employerContribution = Math.Round(baseSalary * BhxhEmployerRate, 0, MidpointRounding.AwayFromZero);
        var totalMonthly = employeeContribution + employerContribution;

        return new InsuranceRecordDto
        {
            Id = entity.Id,
            InsuranceType = "BHXH",
            EmployeeId = entity.EmployeeId,
            EmployeeCode = emp?.EmployeeCode ?? string.Empty,
            EmployeeFullName = emp?.FullName ?? string.Empty,
            DepartmentName = emp?.DepartmentName ?? string.Empty,
            PositionName = emp?.PositionName ?? string.Empty,
            FromMonth = entity.FromMonth,
            ToMonth = entity.ToMonth,
            PeriodDisplay = FormatPeriod(entity.FromMonth, entity.ToMonth),
            UnitName = entity.UnitName,
            SalaryValue = entity.SalaryValue,
            SalaryValueType = entity.SalaryValueType,
            AllowanceValue = entity.AllowanceValue,
            AllowanceValueType = entity.AllowanceValueType,
            EvidenceFileName = entity.EvidenceFileName,
            EvidenceFilePath = entity.EvidenceFilePath,
            SalaryAmount = salaryAmount,
            AllowanceAmount = allowanceAmount,
            BaseSalary = baseSalary,
            TotalMonths = totalMonths,
            EmployeeContributionRate = BhxhEmployeeRate * 100m,
            EmployerContributionRate = BhxhEmployerRate * 100m,
            EmployeeContribution = employeeContribution,
            EmployerContribution = employerContribution,
            TotalMonthlyContribution = totalMonthly,
            TotalContributionAllMonths = totalMonthly * totalMonths,
            IsActived = entity.IsActived,
            CreatedBy = entity.CreatedBy,
            CreatedAt = entity.CreatedAt,
            UpdatedBy = entity.UpdatedBy,
            UpdatedAt = entity.UpdatedAt,
            DeletedBy = entity.DeletedBy,
            DeletedAt = entity.DeletedAt
        };
    }

    public static InsuranceRecordDto MapHealthInsurance(
        HrEmployeeHealthInsurance entity,
        HrEmployee? employee = null)
    {
        var emp = employee ?? entity.Employee;
        var salaryAmount = ConvertToVnd(entity.SalaryValue, entity.SalaryValueType);
        var allowanceType = entity.AllowanceValueType ?? entity.SalaryValueType;
        var allowanceAmount = entity.AllowanceValue.HasValue
            ? ConvertToVnd(entity.AllowanceValue.Value, allowanceType)
            : 0m;

        var baseSalary = salaryAmount + allowanceAmount;
        var totalMonths = CalculateTotalMonths(entity.FromMonth, entity.ToMonth);

        var employeeContribution = Math.Round(baseSalary * BhytEmployeeRate, 0, MidpointRounding.AwayFromZero);
        var employerContribution = Math.Round(baseSalary * BhytEmployerRate, 0, MidpointRounding.AwayFromZero);
        var totalMonthly = employeeContribution + employerContribution;

        return new InsuranceRecordDto
        {
            Id = entity.Id,
            InsuranceType = "BHYT",
            EmployeeId = entity.EmployeeId,
            EmployeeCode = emp?.EmployeeCode ?? string.Empty,
            EmployeeFullName = emp?.FullName ?? string.Empty,
            DepartmentName = emp?.DepartmentName ?? string.Empty,
            PositionName = emp?.PositionName ?? string.Empty,
            FromMonth = entity.FromMonth,
            ToMonth = entity.ToMonth,
            PeriodDisplay = FormatPeriod(entity.FromMonth, entity.ToMonth),
            UnitName = entity.UnitName,
            SalaryValue = entity.SalaryValue,
            SalaryValueType = entity.SalaryValueType,
            AllowanceValue = entity.AllowanceValue,
            AllowanceValueType = entity.AllowanceValueType,
            EvidenceFileName = entity.EvidenceFileName,
            EvidenceFilePath = entity.EvidenceFilePath,
            SalaryAmount = salaryAmount,
            AllowanceAmount = allowanceAmount,
            BaseSalary = baseSalary,
            TotalMonths = totalMonths,
            EmployeeContributionRate = BhytEmployeeRate * 100m,
            EmployerContributionRate = BhytEmployerRate * 100m,
            EmployeeContribution = employeeContribution,
            EmployerContribution = employerContribution,
            TotalMonthlyContribution = totalMonthly,
            TotalContributionAllMonths = totalMonthly * totalMonths,
            IsActived = entity.IsActived,
            CreatedBy = entity.CreatedBy,
            CreatedAt = entity.CreatedAt,
            UpdatedBy = entity.UpdatedBy,
            UpdatedAt = entity.UpdatedAt,
            DeletedBy = entity.DeletedBy,
            DeletedAt = entity.DeletedAt
        };
    }
}
