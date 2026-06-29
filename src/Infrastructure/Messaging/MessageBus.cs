using Listably.Application.Common.Interfaces;
using MassTransit;

namespace Listably.Infrastructure.Messaging;

public class MessageBus : IMessageBus
{
    private readonly IBus _bus;

    public MessageBus(IBus bus)
    {
        _bus = bus;
    }

    public async Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class
    {
        await _bus.Publish(message, ct);
    }
}
