namespace MISEDU.InsuranceDemo.Domain.Exceptions;

/// <summary>
/// Ngoại lệ nền tảng của tầng Domain.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message)
    {
    }
}
