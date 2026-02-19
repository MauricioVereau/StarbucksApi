using Core.mediatOR.Contracts;

namespace Core.MediatOR.Contracts;

public delegate Task<TResponse> RequestHandlerDelegate<TResponse>();

public interface IPipeLineBehavior<TRequest, TResponse> where TRequest: IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next);
}
