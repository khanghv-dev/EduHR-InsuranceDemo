using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Application.Services;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Features.HealthInsurances;

public sealed record GetHealthInsurancesQuery(
    string? Keyword,
    int? IsActived,
    int? EmployeeId) : IQuery<IReadOnlyList<InsuranceRecordDto>>;

public sealed record GetHealthInsuranceByIdQuery(int Id) : IQuery<InsuranceRecordDto>;

public sealed class GetHealthInsurancesQueryHandler
    : IRequestHandler<GetHealthInsurancesQuery, Result<IReadOnlyList<InsuranceRecordDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetHealthInsurancesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<InsuranceRecordDto>>> Handle(
        GetHealthInsurancesQuery request,
        CancellationToken cancellationToken)
    {
        if (request.IsActived.HasValue && request.IsActived.Value is not (BaseEntity.ActiveStatus or BaseEntity.SoftDeletedStatus))
        {
            throw new DomainValidationException(
                "Tham số isActived chỉ chấp nhận 1 (Đang hoạt động), 2 (Đã xóa mềm) hoặc bỏ trống để lấy tất cả.");
        }

        var repo = _unitOfWork.Repository<HrEmployeeHealthInsurance>();
        var items = await repo.GetListAsync(
            predicate: x =>
                (!request.IsActived.HasValue || x.IsActived == request.IsActived.Value) &&
                (!request.EmployeeId.HasValue || x.EmployeeId == request.EmployeeId.Value),
            includeInactive: true,
            cancellationToken: cancellationToken,
            includes: x => x.Employee);

        IEnumerable<HrEmployeeHealthInsurance> filtered = items;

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
            .Select(x => InsuranceCalculationService.MapHealthInsurance(x))
            .ToList();

        return Result<IReadOnlyList<InsuranceRecordDto>>.Success(resultDtos);
    }
}

public sealed class GetHealthInsuranceByIdQueryHandler
    : IRequestHandler<GetHealthInsuranceByIdQuery, Result<InsuranceRecordDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetHealthInsuranceByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<InsuranceRecordDto>> Handle(
        GetHealthInsuranceByIdQuery request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrEmployeeHealthInsurance>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken, x => x.Employee);

        if (entity is null)
        {
            throw new NotFoundException("Quá trình BHYT", request.Id);
        }

        return Result<InsuranceRecordDto>.Success(InsuranceCalculationService.MapHealthInsurance(entity));
    }
}
