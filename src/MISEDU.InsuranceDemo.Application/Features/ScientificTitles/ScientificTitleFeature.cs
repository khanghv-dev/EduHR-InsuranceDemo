using FluentValidation;
using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Features.ScientificTitles;

public sealed record GetScientificTitlesQuery(string? Keyword, int? IsActived)
    : IQuery<IReadOnlyList<CatalogItemDto>>;

public sealed record GetScientificTitleByIdQuery(int Id) : IQuery<CatalogItemDto>;

public sealed record CreateScientificTitleCommand(string Code, string Name, string? Description)
    : ICommand<CatalogItemDto>;

public sealed record UpdateScientificTitleCommand(int Id, string Code, string Name, string? Description)
    : ICommand<CatalogItemDto>;

public sealed record DeleteScientificTitleCommand(int Id) : ICommand<bool>;

public sealed class CreateScientificTitleCommandValidator : AbstractValidator<CreateScientificTitleCommand>
{
    public CreateScientificTitleCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã chức danh khoa học (code) không được để trống.")
            .MaximumLength(32).WithMessage("Mã chức danh khoa học (code) tối đa 32 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên chức danh khoa học (name) không được để trống.")
            .MaximumLength(128).WithMessage("Tên chức danh khoa học (name) tối đa 128 ký tự.");

        RuleFor(x => x.Description)
            .MaximumLength(256).WithMessage("Mô tả (description) tối đa 256 ký tự.");
    }
}

public sealed class UpdateScientificTitleCommandValidator : AbstractValidator<UpdateScientificTitleCommand>
{
    public UpdateScientificTitleCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Mã định danh (id) không hợp lệ.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Mã chức danh khoa học (code) không được để trống.")
            .MaximumLength(32).WithMessage("Mã chức danh khoa học (code) tối đa 32 ký tự.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Tên chức danh khoa học (name) không được để trống.")
            .MaximumLength(128).WithMessage("Tên chức danh khoa học (name) tối đa 128 ký tự.");

        RuleFor(x => x.Description)
            .MaximumLength(256).WithMessage("Mô tả (description) tối đa 256 ký tự.");
    }
}

public sealed class ScientificTitleHandlers :
    IRequestHandler<GetScientificTitlesQuery, Result<IReadOnlyList<CatalogItemDto>>>,
    IRequestHandler<GetScientificTitleByIdQuery, Result<CatalogItemDto>>,
    IRequestHandler<CreateScientificTitleCommand, Result<CatalogItemDto>>,
    IRequestHandler<UpdateScientificTitleCommand, Result<CatalogItemDto>>,
    IRequestHandler<DeleteScientificTitleCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public ScientificTitleHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<CatalogItemDto>>> Handle(
        GetScientificTitlesQuery request,
        CancellationToken cancellationToken)
    {
        if (request.IsActived.HasValue && request.IsActived.Value is not (BaseEntity.ActiveStatus or BaseEntity.SoftDeletedStatus))
        {
            throw new DomainValidationException("Tham số isActived chỉ nhận 1, 2 hoặc để trống.");
        }

        var repo = _unitOfWork.Repository<HrScientificTitle>();
        var items = await repo.GetListAsync(
            predicate: x => !request.IsActived.HasValue || x.IsActived == request.IsActived.Value,
            includeInactive: true,
            cancellationToken: cancellationToken);

        IEnumerable<HrScientificTitle> filtered = items;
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
        GetScientificTitleByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<HrScientificTitle>()
            .GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
        {
            throw new NotFoundException("Chức danh khoa học", request.Id);
        }

        return Result<CatalogItemDto>.Success(MapToDto(entity));
    }

    public async Task<Result<CatalogItemDto>> Handle(
        CreateScientificTitleCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrScientificTitle>();
        var normalizedCode = request.Code.Trim().ToUpperInvariant();

        var isDuplicate = await repo.AnyAsync(
            x => x.Code.ToLower() == normalizedCode.ToLower(),
            includeInactive: true,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new DomainValidationException(
                $"Mã chức danh khoa học '{normalizedCode}' đã tồn tại trong hệ thống.",
                errorCode: "DUPLICATE_CODE");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var entity = new HrScientificTitle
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
        UpdateScientificTitleCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrScientificTitle>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Chức danh khoa học", request.Id);
        }

        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        var isDuplicate = await repo.AnyAsync(
            x => x.Id != request.Id && x.Code.ToLower() == normalizedCode.ToLower(),
            includeInactive: true,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new DomainValidationException(
                $"Mã chức danh khoa học '{normalizedCode}' đã được sử dụng bởi bản ghi khác.",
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
        DeleteScientificTitleCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrScientificTitle>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Chức danh khoa học", request.Id);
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

    private static CatalogItemDto MapToDto(HrScientificTitle x) =>
        new(x.Id, x.Code, x.Name, x.Description, x.IsActived);
}
