using System.Linq.Expressions;
using Moq;
using MISEDU.InsuranceDemo.Application.Abstractions;
using MISEDU.InsuranceDemo.Application.Features.SocialInsurances;
using MISEDU.InsuranceDemo.Domain.Abstractions;
using MISEDU.InsuranceDemo.Domain.Entities;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Tests;

public sealed class SocialInsuranceCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IFileService> _fileServiceMock = new();
    private readonly Mock<IGenericRepository<HrEmployee>> _employeeRepoMock = new();
    private readonly Mock<IGenericRepository<HrEmployeeSocialInsurance>> _bhxhRepoMock = new();

    public SocialInsuranceCommandHandlerTests()
    {
        _unitOfWorkMock.Setup(u => u.Repository<HrEmployee>()).Returns(_employeeRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.Repository<HrEmployeeSocialInsurance>()).Returns(_bhxhRepoMock.Object);
    }

    [Fact]
    public async Task CreateSocialInsurance_ValidRequestWithProof_ShouldSaveFileAndCommitTransaction()
    {
        var employee = new HrEmployee
        {
            Id = 1,
            EmployeeCode = "NV001",
            FullName = "Nguyễn Văn Bá",
            DepartmentName = "Khoa Công nghệ thông tin",
            PositionName = "Trưởng khoa",
            IsActived = BaseEntity.ActiveStatus
        };

        _employeeRepoMock
            .Setup(r => r.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployee, object?>>[]>()))
            .ReturnsAsync(employee);

        _bhxhRepoMock
            .Setup(r => r.GetListAsync(
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, bool>>>(),
                false,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, object?>>[]>()))
            .ReturnsAsync(Array.Empty<HrEmployeeSocialInsurance>());

        _fileServiceMock
            .Setup(f => f.SaveBase64FileAsync("BASE64_DATA", "to-roi-bhxh.pdf", "bhxh", It.IsAny<CancellationToken>()))
            .ReturnsAsync("/uploads/bhxh/to-roi-bhxh_guid.pdf");

        var handler = new CreateSocialInsuranceCommandHandler(_unitOfWorkMock.Object, _fileServiceMock.Object);
        var command = new CreateSocialInsuranceCommand(
            EmployeeId: 1,
            FromMonth: new DateTime(2024, 1, 1),
            ToMonth: new DateTime(2024, 12, 1),
            UnitName: "Khoa Công nghệ thông tin",
            SalaryValue: 6.20m,
            SalaryValueType: 2,
            AllowanceValue: 0.50m,
            AllowanceValueType: 2,
            ProofFileName: "to-roi-bhxh.pdf",
            ProofFileBase64: "BASE64_DATA",
            CreatedBy: 6);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(201, result.StatusCode);
        Assert.NotNull(result.Data);
        Assert.Equal("/uploads/bhxh/to-roi-bhxh_guid.pdf", result.Data.EvidenceFilePath);

        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _bhxhRepoMock.Verify(r => r.AddAsync(It.IsAny<HrEmployeeSocialInsurance>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateSocialInsurance_NonExistentEmployee_ShouldThrowNotFoundExceptionAndNeverBeginTransaction()
    {
        _employeeRepoMock
            .Setup(r => r.GetByIdAsync(
                999,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployee, object?>>[]>()))
            .ReturnsAsync((HrEmployee?)null);

        var handler = new CreateSocialInsuranceCommandHandler(_unitOfWorkMock.Object, _fileServiceMock.Object);
        var command = new CreateSocialInsuranceCommand(
            EmployeeId: 999,
            FromMonth: new DateTime(2024, 1, 1),
            ToMonth: null,
            UnitName: "Khoa Công nghệ thông tin",
            SalaryValue: 4.0m,
            SalaryValueType: 2,
            AllowanceValue: null,
            AllowanceValueType: null,
            ProofFileName: null,
            ProofFileBase64: null,
            CreatedBy: 6);

        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, CancellationToken.None));

        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateSocialInsurance_OverlappingActivePeriod_ShouldThrowOverlapAndNeverSave()
    {
        _employeeRepoMock
            .Setup(r => r.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployee, object?>>[]>()))
            .ReturnsAsync(new HrEmployee { Id = 1, FullName = "Nguyễn Văn Bá", IsActived = 1 });

        _bhxhRepoMock
            .Setup(r => r.GetListAsync(
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, bool>>>(),
                false,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, object?>>[]>()))
            .ReturnsAsync(new List<HrEmployeeSocialInsurance>
            {
                new()
                {
                    Id = 2,
                    EmployeeId = 1,
                    FromMonth = new DateTime(2023, 1, 1),
                    ToMonth = null,
                    IsActived = BaseEntity.ActiveStatus
                }
            });

        var handler = new CreateSocialInsuranceCommandHandler(_unitOfWorkMock.Object, _fileServiceMock.Object);
        var command = new CreateSocialInsuranceCommand(
            EmployeeId: 1,
            FromMonth: new DateTime(2024, 3, 1),
            ToMonth: null,
            UnitName: "Khoa Công nghệ thông tin",
            SalaryValue: 6.56m,
            SalaryValueType: 2,
            AllowanceValue: null,
            AllowanceValueType: null,
            ProofFileName: null,
            ProofFileBase64: null,
            CreatedBy: 6);

        var ex = await Assert.ThrowsAsync<DomainValidationException>(
            () => handler.Handle(command, CancellationToken.None));

        Assert.Equal("INSURANCE_PERIOD_OVERLAP", ex.ErrorCode);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateSocialInsurance_WhenDatabaseSaveFails_ShouldRollbackTransactionAndRethrow()
    {
        _employeeRepoMock
            .Setup(r => r.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployee, object?>>[]>()))
            .ReturnsAsync(new HrEmployee { Id = 1, FullName = "Nguyễn Văn Bá", IsActived = 1 });

        _bhxhRepoMock
            .Setup(r => r.GetListAsync(
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, bool>>>(),
                false,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, object?>>[]>()))
            .ReturnsAsync(Array.Empty<HrEmployeeSocialInsurance>());

        _unitOfWorkMock
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Simulated database write failure."));

        var handler = new CreateSocialInsuranceCommandHandler(_unitOfWorkMock.Object, _fileServiceMock.Object);
        var command = new CreateSocialInsuranceCommand(
            EmployeeId: 1,
            FromMonth: new DateTime(2024, 1, 1),
            ToMonth: new DateTime(2024, 6, 1),
            UnitName: "Khoa Công nghệ thông tin",
            SalaryValue: 4.74m,
            SalaryValueType: 2,
            AllowanceValue: null,
            AllowanceValueType: null,
            ProofFileName: null,
            ProofFileBase64: null,
            CreatedBy: 6);

        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.Handle(command, CancellationToken.None));

        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateSocialInsurance_ExistingRecordWithoutNewFile_ShouldPreserveOldProofAndCommit()
    {
        var existingEntity = new HrEmployeeSocialInsurance
        {
            Id = 5,
            EmployeeId = 1,
            FromMonth = new DateTime(2023, 1, 1),
            ToMonth = null,
            UnitName = "Khoa Công nghệ thông tin",
            SalaryValue = 6.20m,
            SalaryValueType = 2,
            EvidenceFileName = "minh-chung-cu.svg",
            EvidenceFilePath = "/uploads/minh-chung-cu.svg",
            IsActived = BaseEntity.ActiveStatus
        };

        _bhxhRepoMock
            .Setup(r => r.GetByIdAsync(
                5,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, object?>>[]>()))
            .ReturnsAsync(existingEntity);

        _employeeRepoMock
            .Setup(r => r.GetByIdAsync(
                1,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployee, object?>>[]>()))
            .ReturnsAsync(new HrEmployee { Id = 1, FullName = "Nguyễn Văn Bá", IsActived = 1 });

        _bhxhRepoMock
            .Setup(r => r.GetListAsync(
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, bool>>>(),
                false,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, object?>>[]>()))
            .ReturnsAsync(new List<HrEmployeeSocialInsurance> { existingEntity });

        var handler = new UpdateSocialInsuranceCommandHandler(_unitOfWorkMock.Object, _fileServiceMock.Object);
        var command = new UpdateSocialInsuranceCommand(
            Id: 5,
            EmployeeId: 1,
            FromMonth: new DateTime(2023, 1, 1),
            ToMonth: null,
            UnitName: "Khoa Công nghệ thông tin",
            SalaryValue: 6.56m,
            SalaryValueType: 2,
            AllowanceValue: 0.50m,
            AllowanceValueType: 2,
            ProofFileName: null,
            ProofFileBase64: null,
            UpdatedBy: 6);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("/uploads/minh-chung-cu.svg", existingEntity.EvidenceFilePath);
        Assert.NotNull(existingEntity.UpdatedAt);
        _fileServiceMock.Verify(
            f => f.SaveBase64FileAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteSocialInsurance_ExistingRecord_ShouldSoftDeleteSetStatus2AndNeverHardRemove()
    {
        var existingEntity = new HrEmployeeSocialInsurance
        {
            Id = 8,
            EmployeeId = 1,
            FromMonth = new DateTime(2020, 1, 1),
            ToMonth = new DateTime(2022, 12, 1),
            UnitName = "Khoa Công nghệ thông tin",
            SalaryValue = 6.20m,
            SalaryValueType = 2,
            IsActived = BaseEntity.ActiveStatus
        };

        _bhxhRepoMock
            .Setup(r => r.GetByIdAsync(
                8,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, object?>>[]>()))
            .ReturnsAsync(existingEntity);

        var handler = new DeleteSocialInsuranceCommandHandler(_unitOfWorkMock.Object);
        var result = await handler.Handle(new DeleteSocialInsuranceCommand(Id: 8, DeletedBy: 6), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(BaseEntity.SoftDeletedStatus, existingEntity.IsActived);
        Assert.Equal(6, existingEntity.DeletedBy);
        Assert.NotNull(existingEntity.DeletedAt);

        _bhxhRepoMock.Verify(r => r.SoftDelete(existingEntity, 6), Times.Once);
        _bhxhRepoMock.Verify(r => r.Remove(It.IsAny<HrEmployeeSocialInsurance>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteSocialInsurance_NonExistentId_ShouldThrowNotFoundException()
    {
        _bhxhRepoMock
            .Setup(r => r.GetByIdAsync(
                404,
                It.IsAny<CancellationToken>(),
                It.IsAny<Expression<Func<HrEmployeeSocialInsurance, object?>>[]>()))
            .ReturnsAsync((HrEmployeeSocialInsurance?)null);

        var handler = new DeleteSocialInsuranceCommandHandler(_unitOfWorkMock.Object);

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new DeleteSocialInsuranceCommand(Id: 404, DeletedBy: 6), CancellationToken.None));

        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
