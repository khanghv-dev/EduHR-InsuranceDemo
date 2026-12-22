using FluentValidation;
using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Features.AcademicRanks;

public sealed record GetAcademicRanksQuery(string? Keyword, int? IsActived)
    : IQuery<IReadOnlyList<CatalogItemDto>>;

public sealed record GetAcademicRankByIdQuery(int Id) : IQuery<CatalogItemDto>;

public sealed record CreateAcademicRankCommand(string Code, string Name, string? Description)
    : ICommand<CatalogItemDto>;

public sealed record UpdateAcademicRankCommand(int Id, string Code, string Name, string? Description)
    : ICommand<CatalogItemDto>;

public sealed record DeleteAcademicRankCommand(int Id) : ICommand<bool>;

public sealed class CreateAcademicRankCommandValidator : AbstractValidator<CreateAcademicRankCommand>
{
    public CreateAcademicRankCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã học hàm (code) không được để trống.")
            .MaximumLength(32).WithMessage("Mã học hàm (code) tối đa 32 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên học hàm (name) không được để trống.")
            .MaximumLength(128).WithMessage("Tên học hàm (name) tối đa 128 ký tự.");

        RuleFor(x => x.Description)
            .MaximumLength(256).WithMessage("Mô tả (description) tối đa 256 ký tự.");
    }
}

public sealed class UpdateAcademicRankCommandValidator : AbstractValidator<UpdateAcademicRankCommand>
{
    public UpdateAcademicRankCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Mã định danh (id) không hợp lệ.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã học hàm (code) không được để trống.")
            .MaximumLength(32).WithMessage("Mã học hàm (code) tối đa 32 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên học hàm (name) không được để trống.")
            .MaximumLength(128).WithMessage("Tên học hàm (name) tối đa 128 ký tự.");

        RuleFor(x => x.Description)
            .MaximumLength(256).WithMessage("Mô tả (description) tối đa 256 ký tự.");
    }
}

public sealed class AcademicRankHandlers :
    IRequestHandler<GetAcademicRanksQuery, Result<IReadOnlyList<CatalogItemDto>>>,
    IRequestHandler<GetAcademicRankByIdQuery, Result<CatalogItemDto>>,
    IRequestHandler<CreateAcademicRankCommand, Result<CatalogItemDto>>,
    IRequestHandler<UpdateAcademicRankCommand, Result<CatalogItemDto>>,
    IRequestHandler<DeleteAcademicRankCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public AcademicRankHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<CatalogItemDto>>> Handle(
        GetAcademicRanksQuery request,
        CancellationToken cancellationToken)
    {
        if (request.IsActived.HasValue && request.IsActived.Value is not (BaseEntity.ActiveStatus or BaseEntity.SoftDeletedStatus))
        {
            throw new DomainValidationException("Tham số isActived chỉ nhận 1, 2 hoặc để trống.");
        }

        var repo = _unitOfWork.Repository<HrAcademicRank>();
        var items = await repo.GetListAsync(
            predicate: x => !request.IsActived.HasValue || x.IsActived == request.IsActived.Value,
            includeInactive: true,
            cancellationToken: cancellationToken);

        IEnumerable<HrAcademicRank> filtered = items;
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
        GetAcademicRankByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<HrAcademicRank>()
            .GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException("Học hàm", request.Id);
        }

        return Result<CatalogItemDto>.Success(MapToDto(entity));
    }

    public async Task<Result<CatalogItemDto>> Handle(
        CreateAcademicRankCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrAcademicRank>();
        var normalizedCode = request.Code.Trim().ToUpperInvariant();

        var isDuplicate = await repo.AnyAsync(
            x => x.Code.ToLower() == normalizedCode.ToLower(),
            includeInactive: true,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new DomainValidationException(
                $"Mã học hàm '{normalizedCode}' đã tồn tại trong hệ thống.",
                errorCode: "DUPLICATE_CODE");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var entity = new HrAcademicRank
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
        UpdateAcademicRankCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrAcademicRank>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Học hàm", request.Id);
        }

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var isDuplicate = await repo.AnyAsync(
            x => x.Id != request.Id && x.Code.ToLower() == normalizedCode.ToLower(),
            includeInactive: true,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new DomainValidationException(
                $"Mã học hàm '{normalizedCode}' đã được sử dụng bởi bản ghi khác.",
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
        DeleteAcademicRankCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrAcademicRank>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Học hàm", request.Id);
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

    private static CatalogItemDto MapToDto(HrAcademicRank x) =>
        new(x.Id, x.Code, x.Name, x.Description, x.IsActived);
}
