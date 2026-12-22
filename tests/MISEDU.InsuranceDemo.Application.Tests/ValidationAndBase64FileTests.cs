using System.Text;
using MISEDU.InsuranceDemo.Application.Features.SocialInsurances;
using MISEDU.InsuranceDemo.Application.Services;
using MISEDU.InsuranceDemo.Domain.Exceptions;

namespace MISEDU.InsuranceDemo.Application.Tests;

public sealed class ValidationAndBase64FileTests
{
    private readonly CreateSocialInsuranceCommandValidator _validator = new();

    [Fact]
    public void Validator_ValidSocialInsuranceCommand_ShouldPassWithoutErrors()
    {
        var command = new CreateSocialInsuranceCommand(
            EmployeeId: 1,
            FromMonth: new DateTime(2024, 1, 1),
            ToMonth: new DateTime(2024, 12, 1),
            UnitName: "Khoa Công nghệ thông tin",
            SalaryValue: 4.74m,
            SalaryValueType: 2,
            AllowanceValue: 0.25m,
            AllowanceValueType: 2,
            ProofFileName: null,
            ProofFileBase64: null,
            CreatedBy: 6);

        var result = _validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_WhenSalaryIsZeroOrNegative_ShouldFailValidation()
    {
        var command = new CreateSocialInsuranceCommand(
            EmployeeId: 1,
            FromMonth: new DateTime(2024, 1, 1),
            ToMonth: null,
            UnitName: "Khoa Công nghệ thông tin",
            SalaryValue: 0m,
            SalaryValueType: 2,
            AllowanceValue: null,
            AllowanceValueType: null,
            ProofFileName: null,
            ProofFileBase64: null,
            CreatedBy: 6);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateSocialInsuranceCommand.SalaryValue));
    }

    [Fact]
    public void Validator_WhenFromMonthGreaterThanToMonth_ShouldFailValidation()
    {
        var command = new CreateSocialInsuranceCommand(
            EmployeeId: 1,
            FromMonth: new DateTime(2025, 6, 1),
            ToMonth: new DateTime(2024, 5, 1),
            UnitName: "Khoa Kinh tế - Quản trị",
            SalaryValue: 12_000_000m,
            SalaryValueType: 1,
            AllowanceValue: null,
            AllowanceValueType: null,
            ProofFileName: null,
            ProofFileBase64: null,
            CreatedBy: 6);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "toMonth");
    }

    [Fact]
    public void Validator_WhenBase64ProvidedWithoutFileName_ShouldFailValidation()
    {
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("<svg></svg>"));
        var command = new CreateSocialInsuranceCommand(
            EmployeeId: 1,
            FromMonth: new DateTime(2024, 1, 1),
            ToMonth: null,
            UnitName: "Khoa Công nghệ thông tin",
            SalaryValue: 5.0m,
            SalaryValueType: 2,
            AllowanceValue: null,
            AllowanceValueType: null,
            ProofFileName: "",
            ProofFileBase64: base64,
            CreatedBy: 6);

        var result = _validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateSocialInsuranceCommand.ProofFileName));
    }

    [Fact]
    public void Base64FileHelper_ValidSvgDataUri_ShouldStripPrefixAndDecodeBytes()
    {
        var rawContent = "<svg xmlns=\"http://www.w3.org/2000/svg\"></svg>";
        var dataUri = "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(rawContent));

        var (bytes, ext) = Base64FileHelper.ParseAndValidate(dataUri, "minh-chung-mau.SVG");

        Assert.Equal(".svg", ext);
        Assert.Equal(rawContent, Encoding.UTF8.GetString(bytes));
    }

    [Fact]
    public void Base64FileHelper_DisallowedExecutableExtension_ShouldThrowInvalidProofFile()
    {
        var base64 = Convert.ToBase64String(new byte[] { 1, 2, 3, 4 });

        var ex = Assert.Throws<DomainValidationException>(
            () => Base64FileHelper.ParseAndValidate(base64, "malicious.exe"));

        Assert.Equal("INVALID_PROOF_FILE", ex.ErrorCode);
    }
}
