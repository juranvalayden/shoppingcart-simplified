using Stores.Tests.Helpers;
using Stores.Tests.Server.Dtos;
using Stores.Tests.Server.Interfaces;

namespace Stores.Tests.Server.Services;

public class PriceService(
    IHttpClientFactory httpClientFactory,
    JsonSerializerOptionsWrapper jsonSerializerOptionsWrapper)
    : IPriceService
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
    private readonly JsonSerializerOptionsWrapper _jsonSerializerOptionsWrapper = jsonSerializerOptionsWrapper ?? throw new ArgumentNullException(nameof(jsonSerializerOptionsWrapper));

    public async Task<PriceDto?> GetPriceByProductNameAsync(string productName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productName)) return null;

        try
        {
            var httpClient = _httpClientFactory.CreateClient(StoreConstants.ClientName);

            var endpoint = $"/dummy-api/{productName}.json";

            using var response = await httpClient.GetAsync(endpoint, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

            response.EnsureSuccessStatusCode();

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            return await JsonSerializer.DeserializeAsync<PriceDto?>(stream, _jsonSerializerOptionsWrapper.Options, cancellationToken);
        }
        catch (Exception)
        {
            return null;
        }
    }
}