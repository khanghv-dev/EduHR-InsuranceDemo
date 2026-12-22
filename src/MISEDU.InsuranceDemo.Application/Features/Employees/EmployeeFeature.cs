using FluentValidation;
using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Features.Employees;

public sealed record GetEmployeesQuery(string? Keyword, int? IsActived)
    : IQuery<IReadOnlyList<EmployeeDto>>;

public sealed record GetEmployeeByIdQuery(int Id) : IQuery<EmployeeDto>;

public sealed record CreateEmployeeCommand(
    string EmployeeCode,
    string FullName,
    string Gender,
    DateTime DateOfBirth,
    string Email,
    string PhoneNumber,
    string DepartmentName,
    string PositionName,
    int SalaryBenefitMethodId,
    int AcademicRankId,
    int ScientificTitleId) : ICommand<EmployeeDto>;

public sealed record UpdateEmployeeCommand(
    int Id,
    string EmployeeCode,
    string FullName,
    string Gender,
    DateTime DateOfBirth,
    string Email,
    string PhoneNumber,
    string DepartmentName,
    string PositionName,
    int SalaryBenefitMethodId,
    int AcademicRankId,
    int ScientificTitleId) : ICommand<EmployeeDto>;

public sealed record DeleteEmployeeCommand(int Id) : ICommand<bool>;

public sealed class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
        RuleFor(x => x.EmployeeCode)
            .NotEmpty().WithMessage("Mã nhân sự (employeeCode) không được để trống.")
            .MaximumLength(32).WithMessage("Mã nhân sự (employeeCode) tối đa 32 ký tự.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Họ và tên nhân sự (fullName) không được để trống.")
            .MaximumLength(128).WithMessage("Họ và tên (fullName) tối đa 128 ký tự.");

        RuleFor(x => x.Gender)
            .NotEmpty().WithMessage("Giới tính (gender) không được để trống.")
            .MaximumLength(16);

        RuleFor(x => x.DateOfBirth)
            .Must(d => d != default && d.Year is >= 1940 and <= 2015)
            .WithMessage("Ngày sinh (dateOfBirth) không hợp lệ.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email không được để trống.")
            .EmailAddress().WithMessage("Định dạng email không hợp lệ.")
            .MaximumLength(128);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Số điện thoại (phoneNumber) không được để trống.")
            .MaximumLength(20);

        RuleFor(x => x.DepartmentName)
            .NotEmpty().WithMessage("Phòng ban/Khoa (departmentName) không được để trống.")
            .MaximumLength(128);

        RuleFor(x => x.PositionName)
            .NotEmpty().WithMessage("Chức vụ (positionName) không được để trống.")
            .MaximumLength(128);

        RuleFor(x => x.SalaryBenefitMethodId)
            .GreaterThan(0).WithMessage("Vui lòng chọn Hình thức hưởng lương hợp lệ.");

        RuleFor(x => x.AcademicRankId)
            .GreaterThan(0).WithMessage("Vui lòng chọn Học hàm hợp lệ.");

        RuleFor(x => x.ScientificTitleId)
            .GreaterThan(0).WithMessage("Vui lòng chọn Chức danh khoa học hợp lệ.");
    }
}

public sealed class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("Mã định danh nhân sự (id) không hợp lệ.");

        RuleFor(x => x.EmployeeCode)
            .NotEmpty().WithMessage("Mã nhân sự (employeeCode) không được để trống.")
            .MaximumLength(32).WithMessage("Mã nhân sự (employeeCode) tối đa 32 ký tự.");

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Họ và tên nhân sự (fullName) không được để trống.")
            .MaximumLength(128).WithMessage("Họ và tên (fullName) tối đa 128 ký tự.");

        RuleFor(x => x.Gender)
            .NotEmpty().WithMessage("Giới tính (gender) không được để trống.")
            .MaximumLength(16);

        RuleFor(x => x.DateOfBirth)
            .Must(d => d != default && d.Year is >= 1940 and <= 2015)
            .WithMessage("Ngày sinh (dateOfBirth) không hợp lệ.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email không được để trống.")
            .EmailAddress().WithMessage("Định dạng email không hợp lệ.")
            .MaximumLength(128);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Số điện thoại (phoneNumber) không được để trống.")
            .MaximumLength(20);

        RuleFor(x => x.DepartmentName)
            .NotEmpty().WithMessage("Phòng ban/Khoa (departmentName) không được để trống.")
            .MaximumLength(128);

        RuleFor(x => x.PositionName)
            .NotEmpty().WithMessage("Chức vụ (positionName) không được để trống.")
            .MaximumLength(128);

        RuleFor(x => x.SalaryBenefitMethodId)
            .GreaterThan(0).WithMessage("Vui lòng chọn Hình thức hưởng lương hợp lệ.");

        RuleFor(x => x.AcademicRankId)
            .GreaterThan(0).WithMessage("Vui lòng chọn Học hàm hợp lệ.");

        RuleFor(x => x.ScientificTitleId)
            .GreaterThan(0).WithMessage("Vui lòng chọn Chức danh khoa học hợp lệ.");
    }
}

public sealed class EmployeeHandlers :
    IRequestHandler<GetEmployeesQuery, Result<IReadOnlyList<EmployeeDto>>>,
    IRequestHandler<GetEmployeeByIdQuery, Result<EmployeeDto>>,
    IRequestHandler<CreateEmployeeCommand, Result<EmployeeDto>>,
    IRequestHandler<UpdateEmployeeCommand, Result<EmployeeDto>>,
    IRequestHandler<DeleteEmployeeCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public EmployeeHandlers(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<EmployeeDto>>> Handle(
        GetEmployeesQuery request,
        CancellationToken cancellationToken)
    {
        if (request.IsActived.HasValue && request.IsActived.Value is not (BaseEntity.ActiveStatus or BaseEntity.SoftDeletedStatus))
        {
            throw new DomainValidationException("Tham số isActived chỉ nhận 1, 2 hoặc để trống.");
        }

        var repo = _unitOfWork.Repository<HrEmployee>();
        var items = await repo.GetListAsync(
            predicate: x => !request.IsActived.HasValue || x.IsActived == request.IsActived.Value,
            includeInactive: true,
            cancellationToken: cancellationToken,
            includes: [x => x.SalaryBenefitMethod, x => x.AcademicRank, x => x.ScientificTitle]);

        IEnumerable<HrEmployee> filtered = items;
        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var kw = request.Keyword.Trim();
            filtered = filtered.Where(x =>
                x.EmployeeCode.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.Email.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.PhoneNumber.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.DepartmentName.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                x.PositionName.Contains(kw, StringComparison.OrdinalIgnoreCase));
        }

        var dtos = filtered
            .OrderBy(x => x.Id)
            .Select(emp => MapToDto(emp, emp.SalaryBenefitMethod, emp.AcademicRank, emp.ScientificTitle))
            .ToList();

        return Result<IReadOnlyList<EmployeeDto>>.Success(dtos);
    }

    public async Task<Result<EmployeeDto>> Handle(
        GetEmployeeByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<HrEmployee>().GetByIdAsync(
            request.Id,
            cancellationToken,
            x => x.SalaryBenefitMethod,
            x => x.AcademicRank,
            x => x.ScientificTitle);

        if (entity is null)
        {
            throw new NotFoundException("Hồ sơ nhân sự", request.Id);
        }

        return Result<EmployeeDto>.Success(
            MapToDto(entity, entity.SalaryBenefitMethod, entity.AcademicRank, entity.ScientificTitle));
    }

    public async Task<Result<EmployeeDto>> Handle(
        CreateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        var (benefitMethod, academicRank, scientificTitle) = await EnsureCatalogReferencesExistAsync(
            request.SalaryBenefitMethodId,
            request.AcademicRankId,
            request.ScientificTitleId,
            cancellationToken);

        var repo = _unitOfWork.Repository<HrEmployee>();
        var normalizedCode = request.EmployeeCode.Trim().ToUpperInvariant();

        var isDuplicate = await repo.AnyAsync(
            x => x.EmployeeCode.ToLower() == normalizedCode.ToLower(),
            includeInactive: true,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new DomainValidationException(
                $"Mã nhân sự '{normalizedCode}' đã tồn tại trong hệ thống.",
                errorCode: "DUPLICATE_CODE");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            var entity = new HrEmployee
            {
                EmployeeCode = normalizedCode,
                FullName = request.FullName.Trim(),
                Gender = request.Gender.Trim(),
                DateOfBirth = request.DateOfBirth.Date,
                Email = request.Email.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                DepartmentName = request.DepartmentName.Trim(),
                PositionName = request.PositionName.Trim(),
                SalaryBenefitMethodId = request.SalaryBenefitMethodId,
                AcademicRankId = request.AcademicRankId,
                ScientificTitleId = request.ScientificTitleId,
                IsActived = BaseEntity.ActiveStatus
            };

            await repo.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<EmployeeDto>.Success(
                MapToDto(entity, benefitMethod, academicRank, scientificTitle),
                statusCode: 201);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<EmployeeDto>> Handle(
        UpdateEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrEmployee>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Hồ sơ nhân sự", request.Id);
        }

        var (benefitMethod, academicRank, scientificTitle) = await EnsureCatalogReferencesExistAsync(
            request.SalaryBenefitMethodId,
            request.AcademicRankId,
            request.ScientificTitleId,
            cancellationToken);

        var normalizedCode = request.EmployeeCode.Trim().ToUpperInvariant();
        var isDuplicate = await repo.AnyAsync(
            x => x.Id != request.Id && x.EmployeeCode.ToLower() == normalizedCode.ToLower(),
            includeInactive: true,
            cancellationToken: cancellationToken);

        if (isDuplicate)
        {
            throw new DomainValidationException(
                $"Mã nhân sự '{normalizedCode}' đã được sử dụng bởi hồ sơ khác.",
                errorCode: "DUPLICATE_CODE");
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.EmployeeCode = normalizedCode;
            entity.FullName = request.FullName.Trim();
            entity.Gender = request.Gender.Trim();
            entity.DateOfBirth = request.DateOfBirth.Date;
            entity.Email = request.Email.Trim();
            entity.PhoneNumber = request.PhoneNumber.Trim();
            entity.DepartmentName = request.DepartmentName.Trim();
            entity.PositionName = request.PositionName.Trim();
            entity.SalaryBenefitMethodId = request.SalaryBenefitMethodId;
            entity.AcademicRankId = request.AcademicRankId;
            entity.ScientificTitleId = request.ScientificTitleId;

            repo.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result<EmployeeDto>.Success(
                MapToDto(entity, benefitMethod, academicRank, scientificTitle));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<bool>> Handle(
        DeleteEmployeeCommand request,
        CancellationToken cancellationToken)
    {
        var repo = _unitOfWork.Repository<HrEmployee>();
        var entity = await repo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Hồ sơ nhân sự", request.Id);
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

    private async Task<(HrSalaryBenefitMethod, HrAcademicRank, HrScientificTitle)> EnsureCatalogReferencesExistAsync(
        int salaryBenefitMethodId,
        int academicRankId,
        int scientificTitleId,
        CancellationToken cancellationToken)
    {
        var benefitMethod = await _unitOfWork.Repository<HrSalaryBenefitMethod>()
            .GetByIdAsync(salaryBenefitMethodId, cancellationToken)
            ?? throw new NotFoundException("Hình thức hưởng lương", salaryBenefitMethodId);

        var academicRank = await _unitOfWork.Repository<HrAcademicRank>()
            .GetByIdAsync(academicRankId, cancellationToken)
            ?? throw new NotFoundException("Học hàm", academicRankId);

        var scientificTitle = await _unitOfWork.Repository<HrScientificTitle>()
            .GetByIdAsync(scientificTitleId, cancellationToken)
            ?? throw new NotFoundException("Chức danh khoa học", scientificTitleId);

        return (benefitMethod, academicRank, scientificTitle);
    }

    private static EmployeeDto MapToDto(
        HrEmployee x,
        HrSalaryBenefitMethod? benefitMethod,
        HrAcademicRank? academicRank,
        HrScientificTitle? scientificTitle) =>
        new(
            Id: x.Id,
            EmployeeCode: x.EmployeeCode,
            FullName: x.FullName,
            Gender: x.Gender,
            DateOfBirth: x.DateOfBirth,
            Email: x.Email,
            PhoneNumber: x.PhoneNumber,
            DepartmentName: x.DepartmentName,
            PositionName: x.PositionName,
            SalaryBenefitMethodId: x.SalaryBenefitMethodId,
            SalaryBenefitMethodName: benefitMethod?.Name ?? string.Empty,
            AcademicRankId: x.AcademicRankId,
            AcademicRankName: academicRank?.Name ?? string.Empty,
            ScientificTitleId: x.ScientificTitleId,
            ScientificTitleName: scientificTitle?.Name ?? string.Empty,
            IsActived: x.IsActived);
}
