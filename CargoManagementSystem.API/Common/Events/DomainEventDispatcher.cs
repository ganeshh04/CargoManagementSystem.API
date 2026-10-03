using Microsoft.Extensions.DependencyInjection;

namespace CargoManagementSystem.API.Common.Events
{
    public class DomainEventDispatcher : IDomainEventDispatcher
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DomainEventDispatcher> _logger;

        public DomainEventDispatcher(
            IServiceProvider serviceProvider,
            ILogger<DomainEventDispatcher> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task DispatchAsync<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent
        {
            var handlers = _serviceProvider.GetServices<IDomainEventHandler<TEvent>>();

            foreach (var handler in handlers)
            {
                try
                {
                    await handler.HandleAsync(domainEvent);
                }
                catch (Exception ex)
                {
                    // One observer failing must never break the others,
                    // and must never break the operation that raised the event.
                    _logger.LogError(ex,
                        "Domain event handler {Handler} failed for event {Event}",
                        handler.GetType().Name, typeof(TEvent).Name);
                }
            }
        }
    }
}