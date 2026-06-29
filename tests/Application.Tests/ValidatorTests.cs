using Listably.Application.Features.Descriptions.Generate;
using Listably.Application.Features.Listings.Import;

namespace Listably.Application.Tests;

public class ValidatorTests
{
    [Fact]
    public void ImportListingValidator_EmptyMlsId_Fails()
    {
        var validator = new ImportListingValidator();
        var command = new ImportListingCommand("", "{}", []);
        var result = validator.Validate(command);
        Assert.False(result.IsValid);
    }

    [Fact]
    public void ImportListingValidator_ValidCommand_Passes()
    {
        var validator = new ImportListingValidator();
        var command = new ImportListingCommand("MLS-001", "{\"address\":\"123 Main\",\"city\":\"Springfield\",\"price\":450000,\"bedrooms\":3,\"bathrooms\":2,\"squareFeet\":1800}", []);
        var result = validator.Validate(command);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void ImportListingValidator_EmptyPropertyData_Fails()
    {
        var validator = new ImportListingValidator();
        var command = new ImportListingCommand("MLS-001", "", []);
        var result = validator.Validate(command);
        Assert.False(result.IsValid);
    }

    [Fact]
    public void GenerateDescriptionValidator_EmptyListingId_Fails()
    {
        var validator = new GenerateDescriptionValidator();
        var command = new GenerateDescriptionCommand(Guid.Empty, true, 5, "en-US");
        var result = validator.Validate(command);
        Assert.False(result.IsValid);
    }

    [Fact]
    public void GenerateDescriptionValidator_ValidCommand_Passes()
    {
        var validator = new GenerateDescriptionValidator();
        var command = new GenerateDescriptionCommand(Guid.NewGuid(), true, 5, "en-US");
        var result = validator.Validate(command);
        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void GenerateDescriptionValidator_InvalidHighlightCount_Fails(int count)
    {
        var validator = new GenerateDescriptionValidator();
        var command = new GenerateDescriptionCommand(Guid.NewGuid(), true, count, "en-US");
        var result = validator.Validate(command);
        Assert.False(result.IsValid);
    }
}
