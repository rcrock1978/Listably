using Listably.Application.Common.Interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Listably.Infrastructure.Messaging;

public class MessageBus : IMessageBus
{
    private readonly IBus _bus;
    private readonly ILogger<MessageBus> _logger;

    public MessageBus(IBus bus, ILogger<MessageBus> logger)
    {
        _bus = bus;
        _logger = logger;
    }

    public async Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        _logger.LogDebug("Publishing message {MessageType}: {@Message}", typeof(T).Name, message);
        await _bus.Publish(message, ct);
        _logger.LogTrace("Message {MessageType} published successfully", typeof(T).Name);
    }
}
