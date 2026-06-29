using Listably.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.Messaging;

public class MessageBusStub : IMessageBus
{
    private readonly ILogger<MessageBusStub> _logger;

    public MessageBusStub(ILogger<MessageBusStub> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        _logger.LogInformation("Message published: {Type} = {@Message}", typeof(T).Name, message);
        return Task.CompletedTask;
    }
}
