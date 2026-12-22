using MISEDU.InsuranceDemo.Application.Services;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Tests;

public sealed class InsuranceCalculationAndOverlapTests
{
    [Fact]
    public void CalculateTotalMonths_InclusiveClosedPeriod_ShouldReturnExactMonthCount()
    {
        var from = new DateTime(2020, 1, 15);
        var to = new DateTime(2022, 12, 20);

        var months = InsuranceCalculationService.CalculateTotalMonths(from, to);

        Assert.Equal(36, months);
    }

    [Fact]
    public void ConvertToVnd_WhenCoefficientType_ShouldMultiplyBaseReferenceSalary2340000()
    {
        var amount = InsuranceCalculationService.ConvertToVnd(4.74m, valueType: 2);

        Assert.Equal(11_091_600m, amount);
    }

    [Fact]
    public void MapSocialInsurance_WithCoefficientAndAllowance_ShouldCalculate8And17Point5Percent()
    {
        var employee = new HrEmployee
        {
            Id = 1,
            EmployeeCode = "NV001",
            FullName = "Nguyễn Văn Bá",
            DepartmentName = "Khoa Công nghệ thông tin",
            PositionName = "Trưởng khoa"
        };

        var entity = new HrEmployeeSocialInsurance
        {
            Id = 10,
            EmployeeId = 1,
            FromMonth = new DateTime(2024, 1, 1),
            ToMonth = new DateTime(2024, 12, 1),
            UnitName = "Khoa Công nghệ thông tin",
            SalaryValue = 4.74m,
            SalaryValueType = 2,
            AllowanceValue = 0.25m,
            AllowanceValueType = 2,
            IsActived = BaseEntity.ActiveStatus,
            CreatedBy = 6,
            CreatedAt = new DateTime(2026, 12, 1)
        };

        var dto = InsuranceCalculationService.MapSocialInsurance(entity, employee);

        Assert.Equal(11_676_600m, dto.BaseSalary);
        Assert.Equal(12, dto.TotalMonths);
        Assert.Equal(934_128m, dto.EmployeeContribution);
        Assert.Equal(2_043_405m, dto.EmployerContribution);
        Assert.Equal(2_977_533m, dto.TotalMonthlyContribution);
        Assert.Equal(35_730_396m, dto.TotalContributionAllMonths);
    }

    [Fact]
    public void MapHealthInsurance_WithContractVndSalary_ShouldCalculate1Point5And3Percent()
    {
        var entity = new HrEmployeeHealthInsurance
        {
            Id = 11,
            EmployeeId = 6,
            FromMonth = new DateTime(2025, 1, 1),
            ToMonth = new DateTime(2025, 10, 1),
            UnitName = "Phòng Tổ chức - Hành chính",
            SalaryValue = 14_500_000m,
            SalaryValueType = 1,
            AllowanceValue = 1_500_000m,
            AllowanceValueType = 1,
            IsActived = BaseEntity.ActiveStatus,
            CreatedBy = 6,
            CreatedAt = new DateTime(2026, 12, 1)
        };

        var dto = InsuranceCalculationService.MapHealthInsurance(entity);

        Assert.Equal(16_000_000m, dto.BaseSalary);
        Assert.Equal(10, dto.TotalMonths);
        Assert.Equal(240_000m, dto.EmployeeContribution);
        Assert.Equal(480_000m, dto.EmployerContribution);
        Assert.Equal(720_000m, dto.TotalMonthlyContribution);
        Assert.Equal(7_200_000m, dto.TotalContributionAllMonths);
    }

    [Fact]
    public void EnsureNoPeriodOverlap_ConsecutiveNonOverlappingPeriods_ShouldNotThrow()
    {
        var existing = new List<(int Id, DateTime FromMonth, DateTime? ToMonth)>
        {
            (1, new DateTime(2020, 1, 1), new DateTime(2022, 12, 1))
        };

        var exception = Record.Exception(() =>
            InsuranceCalculationService.EnsureNoPeriodOverlap(
                newFromMonth: new DateTime(2023, 1, 1),
                newToMonth: null,
                existingActivePeriods: existing,
                excludeRecordId: null,
                insuranceTypeLabel: "BHXH"));

        Assert.Null(exception);
    }

    [Fact]
    public void EnsureNoPeriodOverlap_BoundaryMonthIntersection_ShouldThrowInsurancePeriodOverlap()
    {
        var existing = new List<(int Id, DateTime FromMonth, DateTime? ToMonth)>
        {
            (1, new DateTime(2020, 1, 1), new DateTime(2022, 12, 1))
        };

        var ex = Assert.Throws<DomainValidationException>(() =>
            InsuranceCalculationService.EnsureNoPeriodOverlap(
                newFromMonth: new DateTime(2022, 12, 1),
                newToMonth: new DateTime(2023, 6, 1),
                existingActivePeriods: existing,
                excludeRecordId: null,
                insuranceTypeLabel: "BHXH"));

        Assert.Equal("INSURANCE_PERIOD_OVERLAP", ex.ErrorCode);
    }

    [Fact]
    public void EnsureNoPeriodOverlap_OverlapWithOpenEndedPeriod_ShouldThrowInsurancePeriodOverlap()
    {
        var existing = new List<(int Id, DateTime FromMonth, DateTime? ToMonth)>
        {
            (2, new DateTime(2023, 1, 1), null)
        };

        var ex = Assert.Throws<DomainValidationException>(() =>
            InsuranceCalculationService.EnsureNoPeriodOverlap(
                newFromMonth: new DateTime(2024, 6, 1),
                newToMonth: null,
                existingActivePeriods: existing,
                excludeRecordId: null,
                insuranceTypeLabel: "BHXH"));

        Assert.Equal("INSURANCE_PERIOD_OVERLAP", ex.ErrorCode);
    }

    [Fact]
    public void EnsureNoPeriodOverlap_WhenUpdatingSameRecordId_ShouldExcludeSelfAndPass()
    {
        var existing = new List<(int Id, DateTime FromMonth, DateTime? ToMonth)>
        {
            (5, new DateTime(2023, 1, 1), null)
        };

        var exception = Record.Exception(() =>
            InsuranceCalculationService.EnsureNoPeriodOverlap(
                newFromMonth: new DateTime(2023, 1, 1),
                newToMonth: new DateTime(2025, 12, 1),
                existingActivePeriods: existing,
                excludeRecordId: 5,
                insuranceTypeLabel: "BHXH"));

        Assert.Null(exception);
    }
}
