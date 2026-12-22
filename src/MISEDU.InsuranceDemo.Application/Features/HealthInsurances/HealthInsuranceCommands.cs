using FluentValidation;
using MediatR;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Application.Services;
using MISEDU.InsuranceDemo.Contract.Abstractions;
using MISEDU.InsuranceDemo.Contract.DTOs;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Features.HealthInsurances;

public sealed record CreateHealthInsuranceCommand(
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

public sealed record UpdateHealthInsuranceCommand(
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

public sealed record DeleteHealthInsuranceCommand(int Id, int DeletedBy = 6) : ICommand<bool>;

public sealed class CreateHealthInsuranceCommandValidator : AbstractValidator<CreateHealthInsuranceCommand>
{
    public CreateHealthInsuranceCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .GreaterThan(0)
            .WithMessage("Mã nhân sự (employeeId) phải lớn hơn 0.");

        RuleFor(x => x.UnitName)
            .NotEmpty()
            .WithMessage("Đơn vị đóng BHYT (unitName) không được để trống.")
            .MaximumLength(256)
            .WithMessage("Đơn vị đóng BHYT (unitName) không được vượt quá 256 ký tự.");

        RuleFor(x => x.SalaryValue)
            .GreaterThan(0)
            .WithMessage("Mức lương/hệ số đóng BHYT (salaryValue) phải lớn hơn 0.");

        RuleFor(x => x.SalaryValueType)
            .Must(t => t is 1 or 2)
            .WithMessage("Loại mức lương (salaryValueType) chỉ chấp nhận 1 (Số tiền VNĐ) hoặc 2 (Hệ số).");

        When(x => x.AllowanceValue.HasValue, () =>
        {
            RuleFor(x => x.AllowanceValue!.Value)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Phụ cấp đóng BHYT (allowanceValue) không được là số âm.");
        });

        When(x => x.AllowanceValueType.HasValue, () =>
        {
            RuleFor(x => x.AllowanceValueType!.Value)
                .Must(t => t is 1 or 2)
                .WithMessage("Loại phụ cấp (allowanceValueType) chỉ chấp nhận 1 (Số tiền VNĐ) hoặc 2 (Hệ số).");
        });

        RuleFor(x => x.FromMonth)
            .Must(d => d != default && d.Year is >= 1970 and <= 2100)
            .WithMessage("Tháng bắt đầu đóng BHYT (fromMonth) không hợp lệ.");

        When(x => x.ToMonth.HasValue, () =>
        {
            RuleFor(x => x.ToMonth!.Value)
                .Must(d => d != default && d.Year is >= 1970 and <= 2100)
                .WithMessage("Tháng kết thúc đóng BHYT (toMonth) không hợp lệ.");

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

public sealed class UpdateHealthInsuranceCommandValidator : AbstractValidator<UpdateHealthInsuranceCommand>
{
    public UpdateHealthInsuranceCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Mã bản ghi BHYT (id) không hợp lệ.");

        RuleFor(x => x.EmployeeId)
            .GreaterThan(0)
            .WithMessage("Mã nhân sự (employeeId) phải lớn hơn 0.");

        RuleFor(x => x.UnitName)
            .NotEmpty()
            .WithMessage("Đơn vị đóng BHYT (unitName) không được để trống.")
            .MaximumLength(256)
            .WithMessage("Đơn vị đóng BHYT (unitName) không được vượt quá 256 ký tự.");

        RuleFor(x => x.SalaryValue)
            .GreaterThan(0)
            .WithMessage("Mức lương/hệ số đóng BHYT (salaryValue) phải lớn hơn 0.");

        RuleFor(x => x.SalaryValueType)
            .Must(t => t is 1 or 2)
            .WithMessage("Loại mức lương (salaryValueType) chỉ chấp nhận 1 (Số tiền VNĐ) hoặc 2 (Hệ số).");

        When(x => x.AllowanceValue.HasValue, () =>
        {
            RuleFor(x => x.AllowanceValue!.Value)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Phụ cấp đóng BHYT (allowanceValue) không được là số âm.");
        });

        When(x => x.AllowanceValueType.HasValue, () =>
        {
            RuleFor(x => x.AllowanceValueType!.Value)
                .Must(t => t is 1 or 2)
                .WithMessage("Loại phụ cấp (allowanceValueType) chỉ chấp nhận 1 (Số tiền VNĐ) hoặc 2 (Hệ số).");
        });

        RuleFor(x => x.FromMonth)
            .Must(d => d != default && d.Year is >= 1970 and <= 2100)
            .WithMessage("Tháng bắt đầu đóng BHYT (fromMonth) không hợp lệ.");

        When(x => x.ToMonth.HasValue, () =>
        {
            RuleFor(x => x.ToMonth!.Value)
                .Must(d => d != default && d.Year is >= 1970 and <= 2100)
                .WithMessage("Tháng kết thúc đóng BHYT (toMonth) không hợp lệ.");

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

public sealed class CreateHealthInsuranceCommandHandler
    : IRequestHandler<CreateHealthInsuranceCommand, Result<InsuranceRecordDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;

    public CreateHealthInsuranceCommandHandler(IUnitOfWork unitOfWork, IFileService fileService)
    {
        _unitOfWork = unitOfWork;
        _fileService = fileService;
    }

    public async Task<Result<InsuranceRecordDto>> Handle(
        CreateHealthInsuranceCommand request,
        CancellationToken cancellationToken)
    {
        var employeeRepo = _unitOfWork.Repository<HrEmployee>();
        var employee = await employeeRepo.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException("Hồ sơ nhân sự", request.EmployeeId);
        }

        var bhytRepo = _unitOfWork.Repository<HrEmployeeHealthInsurance>();
        var existingActiveRecords = await bhytRepo.GetListAsync(
            predicate: x => x.EmployeeId == request.EmployeeId && x.IsActived == BaseEntity.ActiveStatus,
            includeInactive: false,
            cancellationToken: cancellationToken);

        InsuranceCalculationService.EnsureNoPeriodOverlap(
            newFromMonth: request.FromMonth,
            newToMonth: request.ToMonth,
            existingActivePeriods: existingActiveRecords.Select(x => (x.Id, x.FromMonth, x.ToMonth)),
            excludeRecordId: null,
            insuranceTypeLabel: "BHYT");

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
                    subFolder: "bhyt",
                    cancellationToken: cancellationToken);
            }

            var normalizedAllowance = request.AllowanceValue is > 0 ? request.AllowanceValue : null;
            int? normalizedAllowanceType = normalizedAllowance.HasValue
                ? (request.AllowanceValueType ?? request.SalaryValueType)
                : null;

            var entity = new HrEmployeeHealthInsurance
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

            await bhytRepo.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var dto = InsuranceCalculationService.MapHealthInsurance(entity, employee);
            return Result<InsuranceRecordDto>.Success(dto, statusCode: 201);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

public sealed class UpdateHealthInsuranceCommandHandler
    : IRequestHandler<UpdateHealthInsuranceCommand, Result<InsuranceRecordDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFileService _fileService;

    public UpdateHealthInsuranceCommandHandler(IUnitOfWork unitOfWork, IFileService fileService)
    {
        _unitOfWork = unitOfWork;
        _fileService = fileService;
    }

    public async Task<Result<InsuranceRecordDto>> Handle(
        UpdateHealthInsuranceCommand request,
        CancellationToken cancellationToken)
    {
        var bhytRepo = _unitOfWork.Repository<HrEmployeeHealthInsurance>();
        var entity = await bhytRepo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Quá trình BHYT", request.Id);
        }

        var employeeRepo = _unitOfWork.Repository<HrEmployee>();
        var employee = await employeeRepo.GetByIdAsync(request.EmployeeId, cancellationToken);
        if (employee is null)
        {
            throw new NotFoundException("Hồ sơ nhân sự", request.EmployeeId);
        }

        var existingActiveRecords = await bhytRepo.GetListAsync(
            predicate: x => x.EmployeeId == request.EmployeeId && x.IsActived == BaseEntity.ActiveStatus,
            includeInactive: false,
            cancellationToken: cancellationToken);

        InsuranceCalculationService.EnsureNoPeriodOverlap(
            newFromMonth: request.FromMonth,
            newToMonth: request.ToMonth,
            existingActivePeriods: existingActiveRecords.Select(x => (x.Id, x.FromMonth, x.ToMonth)),
            excludeRecordId: request.Id,
            insuranceTypeLabel: "BHYT");

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            if (!string.IsNullOrWhiteSpace(request.ProofFileBase64))
            {
                var safeFileName = Path.GetFileName(request.ProofFileName!.Trim());
                var newFilePath = await _fileService.SaveBase64FileAsync(
                    request.ProofFileBase64,
                    safeFileName,
                    subFolder: "bhyt",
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

            bhytRepo.Update(entity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var dto = InsuranceCalculationService.MapHealthInsurance(entity, employee);
            return Result<InsuranceRecordDto>.Success(dto);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

public sealed class DeleteHealthInsuranceCommandHandler
    : IRequestHandler<DeleteHealthInsuranceCommand, Result<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteHealthInsuranceCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> Handle(
        DeleteHealthInsuranceCommand request,
        CancellationToken cancellationToken)
    {
        var bhytRepo = _unitOfWork.Repository<HrEmployeeHealthInsurance>();
        var entity = await bhytRepo.GetByIdAsync(request.Id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Quá trình BHYT", request.Id);
        }

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            entity.IsActived = BaseEntity.SoftDeletedStatus;
            entity.DeletedBy = request.DeletedBy > 0 ? request.DeletedBy : 6;
            entity.DeletedAt = VietnamTimeHelper.Now();

            bhytRepo.SoftDelete(entity, entity.DeletedBy);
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
