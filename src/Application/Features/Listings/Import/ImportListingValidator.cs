using System.Text.Json;
using FluentValidation;

namespace Listably.Application.Features.Listings.Import;

public class ImportListingValidator : AbstractValidator<ImportListingCommand>
{
    public ImportListingValidator()
    {
        RuleFor(x => x.ExternalMlsId).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PropertyData).NotEmpty();
        RuleFor(x => x.PropertyData).Must(HaveRequiredMlsFields)
            .WithMessage("PropertyData must contain required fields: address, city, price, bedrooms, bathrooms, squareFeet");
    }

    private static bool HaveRequiredMlsFields(string propertyData)
    {
        try
        {
            using var doc = JsonDocument.Parse(propertyData);
            var root = doc.RootElement;

            if (!root.TryGetProperty("address", out var address) || address.GetString() is not { Length: > 0 })
                return false;
            if (!root.TryGetProperty("city", out var city) || city.GetString() is not { Length: > 0 })
                return false;
            if (!root.TryGetProperty("price", out var price) || !price.TryGetDecimal(out var p) || p <= 0)
                return false;
            if (!root.TryGetProperty("bedrooms", out var beds) || !beds.TryGetInt32(out var b) || b <= 0)
                return false;
            if (!root.TryGetProperty("bathrooms", out var baths) || !baths.TryGetDouble(out var ba) || ba <= 0)
                return false;
            if (!root.TryGetProperty("squareFeet", out var sqft) || !sqft.TryGetDouble(out var sf) || sf <= 0)
                return false;

            return true;
        }
        catch
        {
            return false;
        }
    }
}
