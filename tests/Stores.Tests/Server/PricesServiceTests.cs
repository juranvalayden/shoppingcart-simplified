using RichardSzalay.MockHttp;
using Stores.Tests.Helpers;
using Stores.Tests.Server.Services;
using Stores.Tests.TestHelpers;
using Stores.Tests.TestHelpers.Results;

namespace Stores.Tests.Server;

public class PricesServiceTests : IDisposable
{
    private readonly PriceService _sut;
    private readonly Mock<IHttpClientFactory> _httpClientFactoryMock = new();
    private readonly MockHttpMessageHandler _handlerMock = new();
    private readonly JsonSerializerOptionsWrapper _jsonSerializerOptionsWrapper = new();
    private readonly IEnumerable<FailureExpectedResult> _failureExpectedResults;

    public PricesServiceTests()
    {
        _sut = new PriceService(_httpClientFactoryMock.Object, _jsonSerializerOptionsWrapper);
        _failureExpectedResults = TestData.GetFailureExpectedTestResults();
    }

    public void Dispose()
    {
        _handlerMock.Dispose();
    }

    [Theory]
    [MemberData(nameof(TestData.ExpectedResultsForSuccessfulTests), MemberType = typeof(TestData))]
    public async Task GetPriceByProductNameAsync_Should_ReturnOkProductPrice(SuccessfulExpectedResult successfulExpectedResult)
    {
        // Arrange
        PriceServiceTestHelpers.SetupMockClient(_handlerMock, _httpClientFactoryMock, successfulExpectedResult.Endpoint, successfulExpectedResult.StringContent);

        // Act
        var actualResult = await _sut.GetPriceByProductNameAsync(successfulExpectedResult.ProductName, CancellationToken.None);

        // Assert
        PriceServiceTestHelpers.AssertSuccess(actualResult, successfulExpectedResult);
    }

    [Fact]
    public async Task GetPriceByProductNameAsync_Should_ReturnNull_WhenProductNotFound()
    {
        // Arrange
        var expectedResult = _failureExpectedResults.First(x => !string.IsNullOrWhiteSpace(x.ProductName));
        PriceServiceTestHelpers.SetupMockClient(_handlerMock, _httpClientFactoryMock, expectedResult.Endpoint, expectedResult.StringContent, HttpStatusCode.NotFound);
        Assert.NotNull(expectedResult.ProductName);

        // Act
        var actualResult = await _sut.GetPriceByProductNameAsync(expectedResult.ProductName, CancellationToken.None);

        // Assert
        PriceServiceTestHelpers.AssertFailure(actualResult);
    }

    [Fact]
    public async Task GetPriceByProductNameAsync_Should_ReturnNull_WhenProductNameIsEmpty()
    {
        // Arrange
        var expectedResult = _failureExpectedResults.First(x => string.IsNullOrWhiteSpace(x.ProductName));
        PriceServiceTestHelpers.SetupMockClient(_handlerMock, _httpClientFactoryMock, expectedResult.Endpoint, expectedResult.StringContent);
        Assert.NotNull(expectedResult.ProductName);

        // Act
        var actualResult = await _sut.GetPriceByProductNameAsync(expectedResult.ProductName, CancellationToken.None);

        // Assert
        PriceServiceTestHelpers.AssertFailure(actualResult);
    }
}