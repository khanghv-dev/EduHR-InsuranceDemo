using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Application.Services;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Features.SocialInsurances;

public sealed record GetSocialInsurancesQuery(
    string? Keyword,
    int? IsActived,
    int? EmployeeId) : IQuery<IReadOnlyList<InsuranceRecordDto>>;

public sealed record GetSocialInsuranceByIdQuery(int Id) : IQuery<InsuranceRecordDto>;

public sealed class GetSocialInsurancesQueryHandler
    : IRequestHandler<GetSocialInsurancesQuery, Result<IReadOnlyList<InsuranceRecordDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSocialInsurancesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<InsuranceRecordDto>>> Handle(
        GetSocialInsurancesQuery request,
        CancellationToken cancellationToken)
    {
        if (request.IsActived.HasValue && request.IsActived.Value is not (BaseEntity.ActiveStatus or BaseEntity.SoftDeletedStatus))
        {
            throw new DomainValidationException(
                "Tham số isActived chỉ chấp nhận 1 (Đang hoạt động), 2 (Đã xóa mềm) hoặc bỏ trống để lấy tất cả.");
        }

        var repo = _unitOfWork.Repository<HrEmployeeSocialInsurance>();
        var items = await repo.GetListAsync(
            predicate: x =>
                (!request.IsActived.HasValue || x.IsActived == request.IsActived.Value) &&
                (!request.EmployeeId.HasValue || x.EmployeeId == request.EmployeeId.Value),
            includeInactive: true,
            cancellationToken: cancellationToken,
            includes: x => x.Employee);

        IEnumerable<HrEmployeeSocialInsurance> filtered = items;

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var kw = request.Keyword.Trim();
            filtered = filtered.Where(x =>
                x.UnitName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                (x.EvidenceFileName?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (x.Employee?.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (x.Employee?.EmployeeCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var resultDtos = filtered
            .OrderBy(x => x.EmployeeId)
            .ThenByDescending(x => x.FromMonth)
            .Select(x => InsuranceCalculationService.MapSocialInsurance(x))
            .ToList();

        return Result<IReadOnlyList<InsuranceRecordDto>>.Success(resultDtos);
    }
}

public sealed class GetSocialInsuranceByIdQueryHandler
    : IRequestHandler<GetSocialInsuranceByIdQuery, Result<InsuranceRecordDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetSocialInsuranceByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<InsuranceRecordDto>> Handle(
        GetSocialInsuranceByIdQuery request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrEmployeeSocialInsurance>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken, x => x.Employee);

        if (entity is null)
        {
            throw new NotFoundException("Quá trình BHXH", request.Id);
        }

        return Result<InsuranceRecordDto>.Success(InsuranceCalculationService.MapSocialInsurance(entity));
    }
}
