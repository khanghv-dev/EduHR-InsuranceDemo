using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MISEDU.InsuranceDemo.Domain.Entities;

namespace MISEDU.InsuranceDemo.Persistence;

/// <summary>
/// Trình khởi tạo cơ sở dữ liệu SQL Server và nạp dữ liệu giả lập sạch 100% bằng tiếng Việt (UTC+7).
/// </summary>
public sealed class DbInitializer
{
    private const string SampleBhxhFileName = "minh-chung-bhxh-mau.svg";
    private const string SampleBhxhFilePath = "/uploads/minh-chung-bhxh-mau.svg";

    private const string SampleBhytFileName = "minh-chung-bhyt-mau.svg";
    private const string SampleBhytFilePath = "/uploads/minh-chung-bhyt-mau.svg";

    private readonly AppDbContext _context;
    private readonly ILogger<DbInitializer> _logger;

    public DbInitializer(AppDbContext context, ILogger<DbInitializer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var created = await _context.Database.EnsureCreatedAsync(cancellationToken);
            if (created)
            {
                _logger.LogInformation("Đã khởi tạo mới cơ sở dữ liệu SQL Server với đủ 6 bảng thiết kế.");
            }

            await SeedMockDataAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Xảy ra lỗi trong quá trình khởi tạo cơ sở dữ liệu SQL Server hoặc nạp Seed Data.");
            throw;
        }
    }

    private async Task SeedMockDataAsync(CancellationToken cancellationToken)
    {
        // Chống nạp trùng dữ liệu khi ứng dụng khởi động lại
        if (await _context.SalaryBenefitMethods.AnyAsync(cancellationToken) ||
            await _context.Employees.AnyAsync(cancellationToken))
        {
            _logger.LogInformation("Cơ sở dữ liệu SQL Server đã có dữ liệu mẫu, bỏ qua bước nạp lại Seed Data.");
            return;
        }

        var vnNow = AppDbContext.GetVietnamNow();

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        // 1. Bảng hrSalaryBenefitMethod (4 bản ghi)
        var benefitMethods = new List<HrSalaryBenefitMethod>
        {
            new()
            {
                Id = 1,
                Code = "XEP_LUONG_LAN_DAU",
                Name = "Xếp lương lần đầu",
                Description = "Áp dụng khi tuyển dụng mới và xếp ngạch bậc lương khởi điểm.",
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 2,
                Code = "DIEU_CHINH_THUONG_XUYEN",
                Name = "Điều chỉnh lương thường xuyên",
                Description = "Nâng bậc lương định kỳ theo niên hạn quy định của đơn vị sự nghiệp.",
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 3,
                Code = "NANG_LUONG_TRUOC_HAN",
                Name = "Nâng lương trước hạn",
                Description = "Nâng bậc lương sớm nhờ đạt thành tích xuất sắc trong giảng dạy và nghiên cứu.",
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 4,
                Code = "LUONG_KHOAN_HOP_DONG",
                Name = "Lương khoán theo hợp đồng",
                Description = "Hưởng mức lương thỏa thuận trọn gói bằng tiền theo hợp đồng lao động.",
                IsActived = BaseEntity.ActiveStatus
            }
        };
        await InsertWithExplicitIdsAsync(benefitMethods, "hrSalaryBenefitMethod", cancellationToken);

        // 2. Bảng hrAcademicRank (3 bản ghi)
        var academicRanks = new List<HrAcademicRank>
        {
            new()
            {
                Id = 1,
                Code = "GS",
                Name = "Giáo sư",
                Description = "Học hàm Giáo sư được công nhận theo quyết định chuẩn chức danh.",
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 2,
                Code = "PGS",
                Name = "Phó Giáo sư",
                Description = "Học hàm Phó Giáo sư được công nhận theo quyết định chuẩn chức danh.",
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 3,
                Code = "CHUA_CO_HOC_HAM",
                Name = "Chưa có học hàm",
                Description = "Nhân sự hiện chưa xét hoặc chưa được phong học hàm.",
                IsActived = BaseEntity.ActiveStatus
            }
        };
        await InsertWithExplicitIdsAsync(academicRanks, "hrAcademicRank", cancellationToken);

        // 3. Bảng hrScientificTitle (4 bản ghi)
        var scientificTitles = new List<HrScientificTitle>
        {
            new()
            {
                Id = 1,
                Code = "GIANG_VIEN_CAO_CAP",
                Name = "Giảng viên cao cấp",
                Description = "Chức danh nghề nghiệp Giảng viên cao cấp (Hạng I).",
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 2,
                Code = "GIANG_VIEN_CHINH",
                Name = "Giảng viên chính",
                Description = "Chức danh nghề nghiệp Giảng viên chính (Hạng II).",
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 3,
                Code = "GIANG_VIEN",
                Name = "Giảng viên",
                Description = "Chức danh nghề nghiệp Giảng viên (Hạng III).",
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 4,
                Code = "NGHIEN_CUU_VIEN",
                Name = "Nghiên cứu viên",
                Description = "Chức danh khoa học chuyên trách nghiên cứu ứng dụng.",
                IsActived = BaseEntity.ActiveStatus
            }
        };
        await InsertWithExplicitIdsAsync(scientificTitles, "hrScientificTitle", cancellationToken);

        // 4. Bảng hrEmployees (6 hồ sơ nhân sự giả lập 100%)
        var employees = new List<HrEmployee>
        {
            new()
            {
                Id = 1,
                EmployeeCode = "NV001",
                FullName = "Nguyễn Văn Bá",
                Gender = "Nam",
                DateOfBirth = new DateTime(1978, 4, 15),
                Email = "ba.nv@misedu-demo.vn",
                PhoneNumber = "0901230101",
                DepartmentName = "Khoa Công nghệ thông tin",
                PositionName = "Trưởng khoa",
                SalaryBenefitMethodId = 2,
                AcademicRankId = 1,
                ScientificTitleId = 1,
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 2,
                EmployeeCode = "NV002",
                FullName = "Trần Thu Hà",
                Gender = "Nữ",
                DateOfBirth = new DateTime(1983, 9, 22),
                Email = "ha.tt@misedu-demo.vn",
                PhoneNumber = "0901230102",
                DepartmentName = "Khoa Kinh tế - Quản trị",
                PositionName = "Phó Trưởng khoa",
                SalaryBenefitMethodId = 3,
                AcademicRankId = 2,
                ScientificTitleId = 2,
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 3,
                EmployeeCode = "NV003",
                FullName = "Lê Minh Tuấn",
                Gender = "Nam",
                DateOfBirth = new DateTime(1990, 2, 10),
                Email = "tuan.lm@misedu-demo.vn",
                PhoneNumber = "0901230103",
                DepartmentName = "Khoa Công nghệ thông tin",
                PositionName = "Giảng viên",
                SalaryBenefitMethodId = 2,
                AcademicRankId = 3,
                ScientificTitleId = 3,
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 4,
                EmployeeCode = "NV004",
                FullName = "Phạm Ngọc Ánh",
                Gender = "Nữ",
                DateOfBirth = new DateTime(1994, 11, 5),
                Email = "anh.pn@misedu-demo.vn",
                PhoneNumber = "0901230104",
                DepartmentName = "Viện Nghiên cứu Khoa học Ứng dụng",
                PositionName = "Nghiên cứu viên",
                SalaryBenefitMethodId = 1,
                AcademicRankId = 3,
                ScientificTitleId = 4,
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 5,
                EmployeeCode = "NV005",
                FullName = "Võ Quốc Bảo",
                Gender = "Nam",
                DateOfBirth = new DateTime(1986, 7, 19),
                Email = "bao.vq@misedu-demo.vn",
                PhoneNumber = "0901230105",
                DepartmentName = "Khoa Khoa học Cơ bản",
                PositionName = "Giảng viên chính",
                SalaryBenefitMethodId = 2,
                AcademicRankId = 2,
                ScientificTitleId = 2,
                IsActived = BaseEntity.ActiveStatus
            },
            new()
            {
                Id = 6,
                EmployeeCode = "NV006",
                FullName = "Đặng Mai Phương",
                Gender = "Nữ",
                DateOfBirth = new DateTime(1996, 3, 28),
                Email = "phuong.dm@misedu-demo.vn",
                PhoneNumber = "0901230106",
                DepartmentName = "Phòng Tổ chức - Hành chính",
                PositionName = "Chuyên viên nhân sự",
                SalaryBenefitMethodId = 4,
                AcademicRankId = 3,
                ScientificTitleId = 3,
                IsActived = BaseEntity.ActiveStatus
            }
        };
        await InsertWithExplicitIdsAsync(employees, "hrEmployees", cancellationToken);

        // 5. Bảng hrEmployeeSocialInsurance (8 bản ghi: 6 isActived = 1, 2 isActived = 2, không trùng khoảng thời gian)
        // salaryValueType / allowanceValueType: 1 = Số tiền (VNĐ), 2 = Hệ số
        const int operatorEmployeeId = 6; // Chuyên viên nhân sự giả lập thực hiện nhập liệu

        var socialInsurances = new List<HrEmployeeSocialInsurance>
        {
            new()
            {
                Id = 1,
                EmployeeId = 1,
                FromMonth = new DateTime(2020, 1, 1),
                ToMonth = new DateTime(2022, 12, 1),
                UnitName = "Khoa Công nghệ thông tin",
                SalaryValue = 6.2000m,
                SalaryValueType = 2,
                AllowanceValue = 0.5000m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhxhFileName,
                EvidenceFilePath = SampleBhxhFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-30)
            },
            new()
            {
                Id = 2,
                EmployeeId = 1,
                FromMonth = new DateTime(2023, 1, 1),
                ToMonth = null,
                UnitName = "Khoa Công nghệ thông tin",
                SalaryValue = 6.5600m,
                SalaryValueType = 2,
                AllowanceValue = 0.5000m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhxhFileName,
                EvidenceFilePath = SampleBhxhFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-25),
                UpdatedBy = operatorEmployeeId,
                UpdatedAt = vnNow.AddDays(-10)
            },
            new()
            {
                Id = 3,
                EmployeeId = 2,
                FromMonth = new DateTime(2021, 3, 1),
                ToMonth = new DateTime(2024, 2, 1),
                UnitName = "Khoa Kinh tế - Quản trị",
                SalaryValue = 4.7400m,
                SalaryValueType = 2,
                AllowanceValue = 0.4000m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhxhFileName,
                EvidenceFilePath = SampleBhxhFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-22)
            },
            new()
            {
                Id = 4,
                EmployeeId = 2,
                FromMonth = new DateTime(2024, 3, 1),
                ToMonth = null,
                UnitName = "Khoa Kinh tế - Quản trị",
                SalaryValue = 5.0800m,
                SalaryValueType = 2,
                AllowanceValue = 0.4000m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhxhFileName,
                EvidenceFilePath = SampleBhxhFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-18)
            },
            new()
            {
                Id = 5,
                EmployeeId = 3,
                FromMonth = new DateTime(2022, 9, 1),
                ToMonth = null,
                UnitName = "Khoa Công nghệ thông tin",
                SalaryValue = 3.3300m,
                SalaryValueType = 2,
                AllowanceValue = null,
                AllowanceValueType = null,
                EvidenceFileName = SampleBhxhFileName,
                EvidenceFilePath = SampleBhxhFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-15)
            },
            new()
            {
                Id = 6,
                EmployeeId = 6,
                FromMonth = new DateTime(2023, 6, 1),
                ToMonth = null,
                UnitName = "Phòng Tổ chức - Hành chính",
                SalaryValue = 14500000m,
                SalaryValueType = 1,
                AllowanceValue = 1500000m,
                AllowanceValueType = 1,
                EvidenceFileName = SampleBhxhFileName,
                EvidenceFilePath = SampleBhxhFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-12)
            },
            new()
            {
                Id = 7,
                EmployeeId = 4,
                FromMonth = new DateTime(2022, 1, 1),
                ToMonth = new DateTime(2022, 12, 1),
                UnitName = "Viện Nghiên cứu Khoa học Ứng dụng",
                SalaryValue = 2.6700m,
                SalaryValueType = 2,
                AllowanceValue = null,
                AllowanceValueType = null,
                EvidenceFileName = SampleBhxhFileName,
                EvidenceFilePath = SampleBhxhFilePath,
                IsActived = BaseEntity.SoftDeletedStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-20),
                DeletedBy = operatorEmployeeId,
                DeletedAt = vnNow.AddDays(-5)
            },
            new()
            {
                Id = 8,
                EmployeeId = 5,
                FromMonth = new DateTime(2019, 9, 1),
                ToMonth = new DateTime(2021, 8, 1),
                UnitName = "Khoa Khoa học Cơ bản",
                SalaryValue = 4.4000m,
                SalaryValueType = 2,
                AllowanceValue = 0.2500m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhxhFileName,
                EvidenceFilePath = SampleBhxhFilePath,
                IsActived = BaseEntity.SoftDeletedStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-14),
                DeletedBy = operatorEmployeeId,
                DeletedAt = vnNow.AddDays(-2)
            }
        };
        await InsertWithExplicitIdsAsync(socialInsurances, "hrEmployeeSocialInsurance", cancellationToken);

        // 6. Bảng hrEmployeeHealthInsurance (8 bản ghi: 6 isActived = 1, 2 isActived = 2, không trùng khoảng thời gian)
        var healthInsurances = new List<HrEmployeeHealthInsurance>
        {
            new()
            {
                Id = 1,
                EmployeeId = 1,
                FromMonth = new DateTime(2020, 1, 1),
                ToMonth = new DateTime(2022, 12, 1),
                UnitName = "Khoa Công nghệ thông tin",
                SalaryValue = 6.2000m,
                SalaryValueType = 2,
                AllowanceValue = 0.5000m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhytFileName,
                EvidenceFilePath = SampleBhytFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-30)
            },
            new()
            {
                Id = 2,
                EmployeeId = 1,
                FromMonth = new DateTime(2023, 1, 1),
                ToMonth = null,
                UnitName = "Khoa Công nghệ thông tin",
                SalaryValue = 6.5600m,
                SalaryValueType = 2,
                AllowanceValue = 0.5000m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhytFileName,
                EvidenceFilePath = SampleBhytFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-25),
                UpdatedBy = operatorEmployeeId,
                UpdatedAt = vnNow.AddDays(-9)
            },
            new()
            {
                Id = 3,
                EmployeeId = 2,
                FromMonth = new DateTime(2024, 3, 1),
                ToMonth = null,
                UnitName = "Khoa Kinh tế - Quản trị",
                SalaryValue = 5.0800m,
                SalaryValueType = 2,
                AllowanceValue = 0.4000m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhytFileName,
                EvidenceFilePath = SampleBhytFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-18)
            },
            new()
            {
                Id = 4,
                EmployeeId = 4,
                FromMonth = new DateTime(2023, 1, 1),
                ToMonth = null,
                UnitName = "Viện Nghiên cứu Khoa học Ứng dụng",
                SalaryValue = 3.0000m,
                SalaryValueType = 2,
                AllowanceValue = null,
                AllowanceValueType = null,
                EvidenceFileName = SampleBhytFileName,
                EvidenceFilePath = SampleBhytFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-16)
            },
            new()
            {
                Id = 5,
                EmployeeId = 5,
                FromMonth = new DateTime(2021, 9, 1),
                ToMonth = null,
                UnitName = "Khoa Khoa học Cơ bản",
                SalaryValue = 4.7400m,
                SalaryValueType = 2,
                AllowanceValue = 0.2500m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhytFileName,
                EvidenceFilePath = SampleBhytFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-13)
            },
            new()
            {
                Id = 6,
                EmployeeId = 6,
                FromMonth = new DateTime(2023, 6, 1),
                ToMonth = null,
                UnitName = "Phòng Tổ chức - Hành chính",
                SalaryValue = 14500000m,
                SalaryValueType = 1,
                AllowanceValue = 1500000m,
                AllowanceValueType = 1,
                EvidenceFileName = SampleBhytFileName,
                EvidenceFilePath = SampleBhytFilePath,
                IsActived = BaseEntity.ActiveStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-12)
            },
            new()
            {
                Id = 7,
                EmployeeId = 3,
                FromMonth = new DateTime(2021, 1, 1),
                ToMonth = new DateTime(2022, 8, 1),
                UnitName = "Khoa Công nghệ thông tin",
                SalaryValue = 3.0000m,
                SalaryValueType = 2,
                AllowanceValue = null,
                AllowanceValueType = null,
                EvidenceFileName = SampleBhytFileName,
                EvidenceFilePath = SampleBhytFilePath,
                IsActived = BaseEntity.SoftDeletedStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-19),
                DeletedBy = operatorEmployeeId,
                DeletedAt = vnNow.AddDays(-4)
            },
            new()
            {
                Id = 8,
                EmployeeId = 2,
                FromMonth = new DateTime(2021, 3, 1),
                ToMonth = new DateTime(2024, 2, 1),
                UnitName = "Khoa Kinh tế - Quản trị",
                SalaryValue = 4.7400m,
                SalaryValueType = 2,
                AllowanceValue = 0.4000m,
                AllowanceValueType = 2,
                EvidenceFileName = SampleBhytFileName,
                EvidenceFilePath = SampleBhytFilePath,
                IsActived = BaseEntity.SoftDeletedStatus,
                CreatedBy = operatorEmployeeId,
                CreatedAt = vnNow.AddDays(-21),
                DeletedBy = operatorEmployeeId,
                DeletedAt = vnNow.AddDays(-1)
            }
        };
        await InsertWithExplicitIdsAsync(healthInsurances, "hrEmployeeHealthInsurance", cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        _logger.LogInformation(
            "Đã nạp thành công Seed Data giả lập sạch: 4 Hình thức hưởng lương, 3 Học hàm, 4 Chức danh KH, 6 Nhân sự, 8 BHXH, 8 BHYT.");
    }

    /// <summary>
    /// Nạp dữ liệu mẫu giữ nguyên khóa chính cố định vào cột IDENTITY của SQL Server
    /// bằng cách bật tạm IDENTITY_INSERT cho đúng bảng đang nạp.
    /// </summary>
    private async Task InsertWithExplicitIdsAsync<TEntity>(
        IEnumerable<TEntity> entities,
        string tableName,
        CancellationToken cancellationToken)
        where TEntity : BaseEntity
    {
        await _context.Set<TEntity>().AddRangeAsync(entities, cancellationToken);

#pragma warning disable EF1002 // Tên bảng là hằng số nội bộ, không nhận từ người dùng
        await _context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [dbo].[{tableName}] ON", cancellationToken);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            await _context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT [dbo].[{tableName}] OFF", cancellationToken);
        }
#pragma warning restore EF1002
    }
}
