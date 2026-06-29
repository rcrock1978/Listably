using Listably.Application.Common.Interfaces;
using Listably.Application.Features.Listings.Import;
using Listably.Domain.Entities;
using Listably.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Listably.Application.Tests;

public class ImportListingHandlerTests
{
    private readonly IListingRepository _repository;
    private readonly IStorageService _storage;
    private readonly IMessageBus _bus;
    private readonly ImportListingHandler _handler;

    public ImportListingHandlerTests()
    {
        _repository = Substitute.For<IListingRepository>();
        _storage = Substitute.For<IStorageService>();
        _bus = Substitute.For<IMessageBus>();
        _handler = new ImportListingHandler(_repository, _storage, _bus, NullLogger<ImportListingHandler>.Instance);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsSuccessResult()
    {
        _repository.ExistsByMlsIdAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var command = new ImportListingCommand("MLS-001", "{\"address\":\"123 Main St\"}", []);
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("MLS-001", result.Value.ExternalMlsId);
        Assert.Equal(ListingState.Ingested.ToString(), result.Value.State);
    }

    [Fact]
    public async Task Handle_DuplicateMlsId_ReturnsFailure()
    {
        _repository.ExistsByMlsIdAsync(Arg.Any<Guid>(), "MLS-001", Arg.Any<CancellationToken>())
            .Returns(true);

        var command = new ImportListingCommand("MLS-001", "{}", []);
        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Contains("already exists", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Handle_ValidCommand_PublishesEvent()
    {
        _repository.ExistsByMlsIdAsync(Arg.Any<Guid>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var command = new ImportListingCommand("MLS-002", "{}", []);
        await _handler.Handle(command, CancellationToken.None);

        await _bus.Received(1).PublishAsync(Arg.Any<ListingImportedEvent>(), Arg.Any<CancellationToken>());
    }
}
