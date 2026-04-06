using Stores.Tests.Helpers;
using Stores.Tests.Server.Dtos;

namespace Stores.Tests.TestHelpers.Results;

public class SuccessfulExpectedResult
{
    private readonly JsonSerializerOptionsWrapper _jsonSerializerOptionsWrapper = new();

    public string ProductName { get; }
    public int Quantity { get; }
    public PriceDto PriceDto { get; }
    public string Endpoint { get; }
    public StringContent StringContent { get; }

    public SuccessfulExpectedResult(string productName, int quantity, PriceDto priceDto)
    {
        ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
        Quantity = quantity;
        PriceDto = priceDto ?? throw new ArgumentNullException(nameof(priceDto));

        Endpoint = $"/dummy-api/{productName}.json";

        var serializedEntity = JsonSerializer.Serialize(PriceDto, _jsonSerializerOptionsWrapper.Options);
        StringContent = new StringContent(serializedEntity, Encoding.UTF8, "application/json");
    }
}