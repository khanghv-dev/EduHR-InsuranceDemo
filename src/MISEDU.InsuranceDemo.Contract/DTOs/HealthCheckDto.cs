namespace MISEDU.InsuranceDemo.Contract.DTOs;

/// <summary>
/// DTO phản hồi trạng thái hoạt động của hệ thống (Health Check).
/// </summary>
public sealed record HealthCheckDto(
    string Service,
    string Status,
    string Environment,
    DateTime TimestampUtc);
