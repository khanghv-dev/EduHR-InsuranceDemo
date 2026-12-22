using FluentValidation;
using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Features.SalaryBenefitMethods;

public sealed record GetSalaryBenefitMethodsQuery(string? Keyword, int? IsActived)
    : IQuery<IReadOnlyList<CatalogItemDto>>;

public sealed record GetSalaryBenefitMethodByIdQuery(int Id) : IQuery<CatalogItemDto>;

public sealed record CreateSalaryBenefitMethodCommand(string Code, string Name, string? Description)
    : ICommand<CatalogItemDto>;

public sealed record UpdateSalaryBenefitMethodCommand(int Id, string Code, string Name, string? Description)
    : ICommand<CatalogItemDto>;

public sealed record DeleteSalaryBenefitMethodCommand(int Id) : ICommand<bool>;

public sealed class CreateSalaryBenefitMethodCommandValidator : AbstractValidator<CreateSalaryBenefitMethodCommand>
{
    public CreateSalaryBenefitMethodCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã hình thức hưởng lương (code) không được để trống.")
            .MaximumLength(32).WithMessage("Mã hình thức hưởng lương (code) tối đa 32 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên hình thức hưởng lương (name) không được để trống.")
            .MaximumLength(128).WithMessage("Tên hình thức hưởng lương (name) tối đa 128 ký tự.");

        RuleFor(x => x.Description)
            .MaximumLength(256).WithMessage("Mô tả (description) tối đa 256 ký tự.");
    }
}

public sealed class UpdateSalaryBenefitMethodCommandValidator : AbstractValidator<UpdateSalaryBenefitMethodCommand>
{
    public UpdateSalaryBenefitMethodCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Mã định danh (id) không hợp lệ.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã hình thức hưởng lương (code) không được để trống.")
            .MaximumLength(32).WithMessage("Mã hình thức hưởng lương (code) tối đa 32 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên hình thức hưởng lương (name) không được để trống.")
            .MaximumLength(128).WithMessage("Tên hình thức hưởng lương (name) tối đa 128 ký tự.");

        RuleFor(x => x.Description)
            .MaximumLength(256).WithMessage("Mô tả (description) tối đa 256 ký tự.");
    }
}

public sealed class SalaryBenefitMethodHandlers :
    IRequestHandler<GetSalaryBenefitMethodsQuery, Result<IReadOnlyList<CatalogItemDto>>>,
    IRequestHandler<GetSalaryBenefitMethodByIdQuery, Result<CatalogItemDto>>,
    IRequestHandler<CreateSalaryBenefitMethodCommand, Result<CatalogItemDto>>,
    IRequestHandler<UpdateSalaryBenefitMethodCommand, Result<CatalogItemDto>>,
    IRequestHandler<DeleteSalaryBenefitMethodCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public SalaryBenefitMethodHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<CatalogItemDto>>> Handle(
        GetSalaryBenefitMethodsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.IsActived.HasValue && request.IsActived.Value is not (BaseEntity.ActiveStatus or BaseEntity.SoftDeletedStatus))
        {
            throw new DomainValidationException("Tham số isActived chỉ nhận 1, 2 hoặc để trống.");
        }

        var repo = _unitOfWork.Repository<HrSalaryBenefitMethod>();
        var items = await repo.GetListAsync(
            predicate: x => !request.IsActived.HasValue || x.IsActived == request.IsActived.Value,
            includeInactive: true,
            cancellationToken: cancellationToken);

        IEnumerable<HrSalaryBenefitMethod> filtered = items;
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var kw = request.Keyword.Trim();
            filtered = filtered.Where(x =>
                x.Code.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.Name.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                (x.Description?.Contains(kw, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        var dtos = filtered
            .OrderBy(x => x.Id)
            .Select(MapToDto)
            .ToList();

        return Result<IReadOnlyList<CatalogItemDto>>.Success(dtos);
    }

    public async Task<Result<CatalogItemDto>> Handle(
        GetSalaryBenefitMethodByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<HrSalaryBenefitMethod>()
            .GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException("Hình thức hưởng lương", request.Id);
        }

        return Result<CatalogItemDto>.Success(MapToDto(entity));
    }

    public async Task<Result<CatalogItemDto>> Handle(
        CreateSalaryBenefitMethodCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrSalaryBenefitMethod>();
        var normalizedCode = request.Code.Trim().ToUpperInvariant();

        var isDuplicate = await repo.AnyAsync(
            x => x.Code.ToLower() == normalizedCode.ToLower(),
            includeInactive: true,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new DomainValidationException(
                $"Mã hình thức hưởng lương '{normalizedCode}' đã tồn tại trong hệ thống.",
                errorCode: "DUPLICATE_CODE");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var entity = new HrSalaryBenefitMethod
            {
                Code = normalizedCode,
                Name = request.Name.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
                IsActived = BaseEntity.ActiveStatus
            };

            await repo.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<CatalogItemDto>.Success(MapToDto(entity), statusCode: 201);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<CatalogItemDto>> Handle(
        UpdateSalaryBenefitMethodCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrSalaryBenefitMethod>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Hình thức hưởng lương", request.Id);
        }

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var isDuplicate = await repo.AnyAsync(
            x => x.Id != request.Id && x.Code.ToLower() == normalizedCode.ToLower(),
            includeInactive: true,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new DomainValidationException(
                $"Mã hình thức hưởng lương '{normalizedCode}' đã được sử dụng bởi bản ghi khác.",
                errorCode: "DUPLICATE_CODE");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.Code = normalizedCode;
            entity.Name = request.Name.Trim();
            entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();

            repo.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<CatalogItemDto>.Success(MapToDto(entity));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<bool>> Handle(
        DeleteSalaryBenefitMethodCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrSalaryBenefitMethod>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Hình thức hưởng lương", request.Id);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            repo.SoftDelete(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<bool>.Success(true);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private static CatalogItemDto MapToDto(HrSalaryBenefitMethod x) =>
        new(x.Id, x.Code, x.Name, x.Description, x.IsActived);
}
