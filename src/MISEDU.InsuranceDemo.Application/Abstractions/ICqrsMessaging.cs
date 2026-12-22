using MediatR;
using MISEDU.InsuranceDemo.Contract.Abstractions;

namespace MISEDU.InsuranceDemo.Application.Abstractions;

public interface ICommand : IRequest<Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
