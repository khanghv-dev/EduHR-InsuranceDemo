using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Application.Services;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Application.Features.Dashboard;

public sealed record GetDashboardSummaryQuery : IQuery<DashboardSummaryDto>;

public sealed class GetDashboardSummaryQueryHandler
    : IRequestHandler<GetDashboardSummaryQuery, Result<DashboardSummaryDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetDashboardSummaryQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<DashboardSummaryDto>> Handle(
        GetDashboardSummaryQuery request,
        CancellationToken cancellationToken)
    {
        var activeEmployees = await _unitOfWork.Repository<HrEmployee>()
            .GetListAsync(includeInactive: false, cancellationToken: cancellationToken);

        var activeSocialEntities = await _unitOfWork.Repository<HrEmployeeSocialInsurance>()
            .GetListAsync(
                predicate: x => x.IsActived == BaseEntity.ActiveStatus,
                includeInactive: false,
                cancellationToken: cancellationToken,
                includes: x => x.Employee);

        var activeHealthEntities = await _unitOfWork.Repository<HrEmployeeHealthInsurance>()
            .GetListAsync(
                predicate: x => x.IsActived == BaseEntity.ActiveStatus,
                includeInactive: false,
                cancellationToken: cancellationToken,
                includes: x => x.Employee);

        var mappedSocial = activeSocialEntities
            .Select(x => InsuranceCalculationService.MapSocialInsurance(x))
            .ToList();

        var mappedHealth = activeHealthEntities
            .Select(x => InsuranceCalculationService.MapHealthInsurance(x))
            .ToList();

        var bhxhEmp = mappedSocial.Sum(x => x.EmployeeContribution);
        var bhxhEmployer = mappedSocial.Sum(x => x.EmployerContribution);
        var bhxhTotal = bhxhEmp + bhxhEmployer;

        var bhytEmp = mappedHealth.Sum(x => x.EmployeeContribution);
        var bhytEmployer = mappedHealth.Sum(x => x.EmployerContribution);
        var bhytTotal = bhytEmp + bhytEmployer;

        var recentActivities = mappedSocial
            .Concat(mappedHealth)
            .Select(x => new RecentInsuranceActivityDto(
                Id: x.Id,
                InsuranceType: x.InsuranceType,
                EmployeeId: x.EmployeeId,
                EmployeeCode: x.EmployeeCode,
                EmployeeFullName: x.EmployeeFullName,
                UnitName: x.UnitName,
                FromMonth: x.FromMonth,
                ToMonth: x.ToMonth,
                PeriodDisplay: x.PeriodDisplay,
                BaseSalary: x.BaseSalary,
                TotalMonthlyContribution: x.TotalMonthlyContribution,
                ProofFilePath: x.ProofFilePath,
                IsActived: x.IsActived,
                LastModifiedAt: x.UpdatedAt ?? x.CreatedAt))
            .OrderByDescending(x => x.LastModifiedAt)
            .Take(5)
            .ToList();

        var summary = new DashboardSummaryDto
        {
            TotalActiveEmployees = activeEmployees.Count,
            ActiveSocialInsuranceCount = mappedSocial.Count,
            ActiveHealthInsuranceCount = mappedHealth.Count,
            MonthlySocialInsuranceEmployeeContribution = bhxhEmp,
            MonthlySocialInsuranceEmployerContribution = bhxhEmployer,
            MonthlySocialInsuranceFund = bhxhTotal,
            MonthlyHealthInsuranceEmployeeContribution = bhytEmp,
            MonthlyHealthInsuranceEmployerContribution = bhytEmployer,
            MonthlyHealthInsuranceFund = bhytTotal,
            TotalMonthlyEmployeeContribution = bhxhEmp + bhytEmp,
            TotalMonthlyEmployerContribution = bhxhEmployer + bhytEmployer,
            TotalMonthlyInsuranceFund = bhxhTotal + bhytTotal,
            RecentActivities = recentActivities
        };

        return Result<DashboardSummaryDto>.Success(summary);
    }
}
