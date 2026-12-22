using FluentValidation;
using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Application.Services;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Features.SocialInsurances;

public sealed record CreateSocialInsuranceCommand(
    int EmployeeId,
    DateTime FromMonth,
    DateTime? ToMonth,
    string UnitName,
    decimal SalaryValue,
    int SalaryValueType,
    decimal? AllowanceValue,
    int? AllowanceValueType,
    string? ProofFileName,
    string? ProofFileBase64,
    int CreatedBy) : ICommand<InsuranceRecordDto>;

public sealed record UpdateSocialInsuranceCommand(
    int Id,
    int EmployeeId,
    DateTime FromMonth,
    DateTime? ToMonth,
    string UnitName,
    decimal SalaryValue,
    int SalaryValueType,
    decimal? AllowanceValue,
    int? AllowanceValueType,
    string? ProofFileName,
    string? ProofFileBase64,
    int UpdatedBy) : ICommand<InsuranceRecordDto>;

public sealed record DeleteSocialInsuranceCommand(int Id, int DeletedBy = 6) : ICommand<bool>;

public sealed class CreateSocialInsuranceCommandValidator : AbstractValidator<CreateSocialInsuranceCommand>
{
    public CreateSocialInsuranceCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0)
            .WithMessage("Mã nhân sự (employeeId) phải lớn hơn 0.");

        RuleFor(x => x.UnitName)
            .NotEmpty()
            .WithMessage("Đơn vị đóng BHXH (unitName) không được để trống.")
            .MaximumLength(256)
            .WithMessage("Đơn vị đóng BHXH (unitName) không được vượt quá 256 ký tự.");

        RuleFor(x => x.SalaryValue)
            .GreaterThan(0)
            .WithMessage("Mức lương/hệ số đóng BHXH (salaryValue) phải lớn hơn 0.");

        RuleFor(x => x.SalaryValueType)
            .Must(t => t is 1 or 2)
            .WithMessage("Loại mức lương (salaryValueType) chỉ chấp nhận 1 (Số tiền VNĐ) hoặc 2 (Hệ số).");

        When(x => x.AllowanceValue.HasValue, () =>
        {
            RuleFor(x => x.AllowanceValue!.Value)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Phụ cấp đóng BHXH (allowanceValue) không được là số âm.");
        });

        When(x => x.AllowanceValueType.HasValue, () =>
        {
            RuleFor(x => x.AllowanceValueType!.Value)
                .Must(t => t is 1 or 2)
                .WithMessage("Loại phụ cấp (allowanceValueType) chỉ chấp nhận 1 (Số tiền VNĐ) hoặc 2 (Hệ số).");
        });

        RuleFor(x => x.FromMonth)
            .Must(d => d != default && d.Year is >= 1970 and <= 2100)
            .WithMessage("Tháng bắt đầu đóng BHXH (fromMonth) không hợp lệ.");

        When(x => x.ToMonth.HasValue, () =>
        {
            RuleFor(x => x.ToMonth!.Value)
                .Must(d => d != default && d.Year is >= 1970 and <= 2100)
                .WithMessage("Tháng kết thúc đóng BHXH (toMonth) không hợp lệ.");

            RuleFor(x => x)
                .Must(x => VietnamTimeHelper.NormalizeToMonthStart(x.FromMonth) <=
                           VietnamTimeHelper.NormalizeToMonthStart(x.ToMonth!.Value))
                .WithName("toMonth")
                .WithMessage("Tháng bắt đầu (fromMonth) không được lớn hơn tháng kết thúc (toMonth).");
        });

        When(x => !string.IsNullOrWhiteSpace(x.ProofFileBase64), () =>
        {
            RuleFor(x => x.ProofFileName)
                .NotEmpty()
                .WithMessage("Vui lòng cung cấp tên tệp minh chứng (proofFileName) khi đính kèm dữ liệu Base64.");
        });

        RuleFor(x => x.CreatedBy)
            .GreaterThan(0)
            .WithMessage("Mã người tạo (createdBy) phải lớn hơn 0.");
    }
}

public sealed class UpdateSocialInsuranceCommandValidator : AbstractValidator<UpdateSocialInsuranceCommand>
{
    public UpdateSocialInsuranceCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Mã bản ghi BHXH (id) không hợp lệ.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0)
            .WithMessage("Mã nhân sự (employeeId) phải lớn hơn 0.");

        RuleFor(x => x.UnitName)
            .NotEmpty()
            .WithMessage("Đơn vị đóng BHXH (unitName) không được để trống.")
            .MaximumLength(256)
            .WithMessage("Đơn vị đóng BHXH (unitName) không được vượt quá 256 ký tự.");

        RuleFor(x => x.SalaryValue)
            .GreaterThan(0)
            .WithMessage("Mức lương/hệ số đóng BHXH (salaryValue) phải lớn hơn 0.");

        RuleFor(x => x.SalaryValueType)
            .Must(t => t is 1 or 2)
            .WithMessage("Loại mức lương (salaryValueType) chỉ chấp nhận 1 (Số tiền VNĐ) hoặc 2 (Hệ số).");

        When(x => x.AllowanceValue.HasValue, () =>
        {
            RuleFor(x => x.AllowanceValue!.Value)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Phụ cấp đóng BHXH (allowanceValue) không được là số âm.");
        });

        When(x => x.AllowanceValueType.HasValue, () =>
        {
            RuleFor(x => x.AllowanceValueType!.Value)
                .Must(t => t is 1 or 2)
                .WithMessage("Loại phụ cấp (allowanceValueType) chỉ chấp nhận 1 (Số tiền VNĐ) hoặc 2 (Hệ số).");
        });

        RuleFor(x => x.FromMonth)
            .Must(d => d != default && d.Year is >= 1970 and <= 2100)
            .WithMessage("Tháng bắt đầu đóng BHXH (fromMonth) không hợp lệ.");

        When(x => x.ToMonth.HasValue, () =>
        {
            RuleFor(x => x.ToMonth!.Value)
                .Must(d => d != default && d.Year is >= 1970 and <= 2100)
                .WithMessage("Tháng kết thúc đóng BHXH (toMonth) không hợp lệ.");

            RuleFor(x => x)
                .Must(x => VietnamTimeHelper.NormalizeToMonthStart(x.FromMonth) <=
                           VietnamTimeHelper.NormalizeToMonthStart(x.ToMonth!.Value))
                .WithName("toMonth")
                .WithMessage("Tháng bắt đầu (fromMonth) không được lớn hơn tháng kết thúc (toMonth).");
        });

        When(x => !string.IsNullOrWhiteSpace(x.ProofFileBase64), () =>
        {
            RuleFor(x => x.ProofFileName)
                .NotEmpty()
                .WithMessage("Vui lòng cung cấp tên tệp minh chứng (proofFileName) khi đính kèm dữ liệu Base64.");
        });

        RuleFor(x => x.UpdatedBy)
            .GreaterThan(0)
            .WithMessage("Mã người cập nhật (updatedBy) phải lớn hơn 0.");
    }
}

public sealed class CreateSocialInsuranceCommandHandler
    : IRequestHandler<CreateSocialInsuranceCommand, Result<InsuranceRecordDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;

    public CreateSocialInsuranceCommandHandler(IUnitOfWork unitOfWork, IFileService fileService)
    {
        _unitOfWork = unitOfWork;
        _fileService = fileService;
    }

    public async Task<Result<InsuranceRecordDto>> Handle(
        CreateSocialInsuranceCommand request,
        CancellationToken cancellationToken)
    {
        var employeeRepo = _unitOfWork.Repository<HrEmployee>();
        var employee = await employeeRepo.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException("Hồ sơ nhân sự", request.EmployeeId);
        }

        var bhxhRepo = _unitOfWork.Repository<HrEmployeeSocialInsurance>();
        var existingActiveRecords = await bhxhRepo.GetListAsync(
            predicate: x => x.EmployeeId == request.EmployeeId && x.IsActived == BaseEntity.ActiveStatus,
            includeInactive: false,
            cancellationToken: cancellationToken);

        InsuranceCalculationService.EnsureNoPeriodOverlap(
            newFromMonth: request.FromMonth,
            newToMonth: request.ToMonth,
            existingActivePeriods: existingActiveRecords.Select(x => (x.Id, x.FromMonth, x.ToMonth)),
            excludeRecordId: null,
            insuranceTypeLabel: "BHXH");

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            string? savedFilePath = null;
            string? savedFileName = null;

            if (!string.IsNullOrWhiteSpace(request.ProofFileBase64))
            {
                savedFileName = Path.GetFileName(request.ProofFileName!.Trim());
                savedFilePath = await _fileService.SaveBase64FileAsync(
                    request.ProofFileBase64,
                    savedFileName,
                    subFolder: "bhxh",
                    cancellationToken: cancellationToken);
            }

            var normalizedAllowance = request.AllowanceValue is > 0 ? request.AllowanceValue : null;
            int? normalizedAllowanceType = normalizedAllowance.HasValue
                ? (request.AllowanceValueType ?? request.SalaryValueType)
                : null;

            var entity = new HrEmployeeSocialInsurance
            {
                EmployeeId = request.EmployeeId,
                FromMonth = VietnamTimeHelper.NormalizeToMonthStart(request.FromMonth),
                ToMonth = request.ToMonth.HasValue
                    ? VietnamTimeHelper.NormalizeToMonthStart(request.ToMonth.Value)
                    : null,
                UnitName = request.UnitName.Trim(),
                SalaryValue = request.SalaryValue,
                SalaryValueType = request.SalaryValueType,
                AllowanceValue = normalizedAllowance,
                AllowanceValueType = normalizedAllowanceType,
                EvidenceFileName = savedFileName,
                EvidenceFilePath = savedFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = request.CreatedBy,
                CreatedAt = VietnamTimeHelper.Now()
            };

            await bhxhRepo.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var dto = InsuranceCalculationService.MapSocialInsurance(entity, employee);
            return Result<InsuranceRecordDto>.Success(dto, statusCode: 201);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

public sealed class UpdateSocialInsuranceCommandHandler
    : IRequestHandler<UpdateSocialInsuranceCommand, Result<InsuranceRecordDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;

    public UpdateSocialInsuranceCommandHandler(IUnitOfWork unitOfWork, IFileService fileService)
    {
        _unitOfWork = unitOfWork;
        _fileService = fileService;
    }

    public async Task<Result<InsuranceRecordDto>> Handle(
        UpdateSocialInsuranceCommand request,
        CancellationToken cancellationToken)
    {
        var bhxhRepo = _unitOfWork.Repository<HrEmployeeSocialInsurance>();
        var entity = await bhxhRepo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Quá trình BHXH", request.Id);
        }

        var employeeRepo = _unitOfWork.Repository<HrEmployee>();
        var employee = await employeeRepo.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException("Hồ sơ nhân sự", request.EmployeeId);
        }

        var existingActiveRecords = await bhxhRepo.GetListAsync(
            predicate: x => x.EmployeeId == request.EmployeeId && x.IsActived == BaseEntity.ActiveStatus,
            includeInactive: false,
            cancellationToken: cancellationToken);

        InsuranceCalculationService.EnsureNoPeriodOverlap(
            newFromMonth: request.FromMonth,
            newToMonth: request.ToMonth,
            existingActivePeriods: existingActiveRecords.Select(x => (x.Id, x.FromMonth, x.ToMonth)),
            excludeRecordId: request.Id,
            insuranceTypeLabel: "BHXH");

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            if (!string.IsNullOrWhiteSpace(request.ProofFileBase64))
            {
                var safeFileName = Path.GetFileName(request.ProofFileName!.Trim());
                var newFilePath = await _fileService.SaveBase64FileAsync(
                    request.ProofFileBase64,
                    safeFileName,
                    subFolder: "bhxh",
                    cancellationToken: cancellationToken);

                entity.EvidenceFileName = safeFileName;
                entity.EvidenceFilePath = newFilePath;
            }

            var normalizedAllowance = request.AllowanceValue is > 0 ? request.AllowanceValue : null;
            int? normalizedAllowanceType = normalizedAllowance.HasValue
                ? (request.AllowanceValueType ?? request.SalaryValueType)
                : null;

            entity.EmployeeId = request.EmployeeId;
            entity.FromMonth = VietnamTimeHelper.NormalizeToMonthStart(request.FromMonth);
            entity.ToMonth = request.ToMonth.HasValue
                ? VietnamTimeHelper.NormalizeToMonthStart(request.ToMonth.Value)
                : null;
            entity.UnitName = request.UnitName.Trim();
            entity.SalaryValue = request.SalaryValue;
            entity.SalaryValueType = request.SalaryValueType;
            entity.AllowanceValue = normalizedAllowance;
            entity.AllowanceValueType = normalizedAllowanceType;
            entity.UpdatedBy = request.UpdatedBy;
            entity.UpdatedAt = VietnamTimeHelper.Now();

            bhxhRepo.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var dto = InsuranceCalculationService.MapSocialInsurance(entity, employee);
            return Result<InsuranceRecordDto>.Success(dto);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

public sealed class DeleteSocialInsuranceCommandHandler
    : IRequestHandler<DeleteSocialInsuranceCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteSocialInsuranceCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(
        DeleteSocialInsuranceCommand request,
        CancellationToken cancellationToken)
    {
        var bhxhRepo = _unitOfWork.Repository<HrEmployeeSocialInsurance>();
        var entity = await bhxhRepo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Quá trình BHXH", request.Id);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.IsActived = BaseEntity.SoftDeletedStatus;
            entity.DeletedBy = request.DeletedBy > 0 ? request.DeletedBy : 6;
            entity.DeletedAt = VietnamTimeHelper.Now();

            bhxhRepo.SoftDelete(entity, entity.DeletedBy);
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
}
