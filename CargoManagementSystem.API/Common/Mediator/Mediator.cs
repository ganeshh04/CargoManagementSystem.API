namespace CargoManagementSystem.API.Common.Mediator
{
    public class Mediator : IMediator
    {
        private readonly IServiceProvider _provider;

        public Mediator(IServiceProvider provider) => _provider = provider;

        public async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request)
        {
            var handlerType = typeof(IRequestHandler<,>)
                .MakeGenericType(request.GetType(), typeof(TResponse));

            // Throws if nobody handles this request: fail loudly, not silently
            dynamic handler = _provider.GetRequiredService(handlerType);
            return await handler.HandleAsync((dynamic)request);
        }
    }
}