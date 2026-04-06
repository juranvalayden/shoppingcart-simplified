using Stores.Tests.Client.DataStore;
using Stores.Tests.Client.Interfaces;
using Stores.Tests.Client.Services;
using Stores.Tests.Server.Interfaces;
using Stores.Tests.TestHelpers;
using Stores.Tests.TestHelpers.Results;

namespace Stores.Tests.Client;

public class CartServiceTests : IDisposable
{
    private readonly ICartService _sut;
    private readonly Mock<IPriceService> _priceServiceMock = new();
    private readonly IEnumerable<SuccessfulExpectedResult> _successfulExpectedResults;
    private readonly IEnumerable<FailureExpectedResult> _failureExpectedResults;

    public CartServiceTests()
    {
        _sut = new CartService(_priceServiceMock.Object);
        _successfulExpectedResults = TestData.GetSuccessfulExpectedResults();
        _failureExpectedResults = TestData.GetFailureExpectedTestResults();

        ShoppingCartDataStore.Reset();
    }

    [Fact]
    public async Task AddCartItemAsync_Should_CalculateCorrectSubTotals()
    {
        // Arrange
        const decimal expectedSubtotal = 15.02m;
        const decimal expectedTax = 1.88m;
        const decimal expectedTotal = 16.90m;

        var cornflakes = _successfulExpectedResults.First(x => x.ProductName == "cornflakes");
        var weetabix = _successfulExpectedResults.First(x => x.ProductName == "weetabix");

        CartServiceTestHelpers.SetupPriceServiceMock(_priceServiceMock, cornflakes.ProductName, cornflakes.PriceDto);
        CartServiceTestHelpers.SetupPriceServiceMock(_priceServiceMock, weetabix.ProductName, weetabix.PriceDto);

        // Act
        await _sut.AddOrUpdateCartItemAsync(cornflakes.ProductName, 2, CancellationToken.None);
        await _sut.AddOrUpdateCartItemAsync(weetabix.ProductName, 1, CancellationToken.None);

        var cartResult = _sut.GetCartDto();

        // Assert
        CartServiceTestHelpers.AssertCartTotals(cartResult, expectedSubtotal, expectedTax, expectedTotal);
    }

    [Fact]
    public async Task RemoveCartItem_Should_CalculateCorrectSubTotals()
    {
        // Arrange
        const decimal expectedSubtotal = 5.04m;
        const decimal expectedTax = 0.63m;
        const decimal expectedTotal = 5.67m;

        var cornflakes = _successfulExpectedResults.First(x => x.ProductName == "cornflakes");
        var weetabix = _successfulExpectedResults.First(x => x.ProductName == "weetabix");

        CartServiceTestHelpers.SetupPriceServiceMock(_priceServiceMock, cornflakes.ProductName, cornflakes.PriceDto);
        CartServiceTestHelpers.SetupPriceServiceMock(_priceServiceMock, weetabix.ProductName, weetabix.PriceDto);

        await _sut.AddOrUpdateCartItemAsync(cornflakes.ProductName, 2, CancellationToken.None);
        await _sut.AddOrUpdateCartItemAsync(weetabix.ProductName, 1, CancellationToken.None);

        // Act
        _sut.RemoveCartItem(weetabix.ProductName, 1);
        var cartResult = _sut.GetCartDto();

        // Assert
        CartServiceTestHelpers.AssertCartTotals(cartResult, expectedSubtotal, expectedTax, expectedTotal);
    }

    [Fact]
    public async Task RemoveCartItem_Should_DecrementQuantity_WhenNotRemovingAll()
    {
        // Arrange
        var cornflakes = _successfulExpectedResults.First(x => x.ProductName == "cornflakes");
        CartServiceTestHelpers.SetupPriceServiceMock(_priceServiceMock, cornflakes.ProductName, cornflakes.PriceDto);

        await _sut.AddOrUpdateCartItemAsync(cornflakes.ProductName, 3, CancellationToken.None);

        // Act
        _sut.RemoveCartItem(cornflakes.ProductName, 1);
        var cartResult = _sut.GetCartDto();

        // Assert
        Assert.Equal(2, cartResult.CartItemDtos[cornflakes.ProductName].Quantity);
    }

    [Fact]
    public async Task RemoveCartItem_Should_RemoveOnlySpecifiedCartItem()
    {
        // Arrange
        var testData = _successfulExpectedResults.Take(2).ToList();

        foreach (var expectedResult in testData)
        {
            CartServiceTestHelpers.SetupPriceServiceMock(_priceServiceMock, expectedResult.ProductName, expectedResult.PriceDto);
            await _sut.AddOrUpdateCartItemAsync(expectedResult.ProductName, expectedResult.Quantity, CancellationToken.None);
        }

        var productToBeRemoved = testData.First();

        // Act
        _sut.RemoveCartItem(productToBeRemoved.ProductName, productToBeRemoved.Quantity);
        var cartResult = _sut.GetCartDto();

        // Assert
        Assert.DoesNotContain(productToBeRemoved.ProductName, cartResult.CartItemDtos.Keys);
    }

    [Fact]
    public void RemoveCartItem_Should_ReturnIfNotInTheCart()
    {
        // Act
        _sut.RemoveCartItem("cornflakes", 1);
        var cartResult = _sut.GetCartDto();

        // Assert
        Assert.Empty(cartResult.CartItemDtos);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-3)]
    public async Task AddCartItemAsync_Should_Throw_WhenQuantityIsInvalid(int invalidQuantity)
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
            await _sut.AddOrUpdateCartItemAsync("cornflakes", invalidQuantity, CancellationToken.None));
    }

    [Fact]
    public async Task AddCartItemAsync_Should_Throw_WhenProductNameIsEmpty()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            await _sut.AddOrUpdateCartItemAsync("", 5, CancellationToken.None));
    }

    [Fact]
    public async Task AddCartItemAsync_Should_NotAddItem_WhenPriceIsNull()
    {
        // Arrange
        var failureResult = _failureExpectedResults.First();
        CartServiceTestHelpers.SetupPriceServiceMock(_priceServiceMock, failureResult.ProductName ?? "invalid", null);

        // Act
        await _sut.AddOrUpdateCartItemAsync(failureResult.ProductName ?? string.Empty, 1, CancellationToken.None);
        var cartResult = _sut.GetCartDto();

        // Assert
        Assert.Empty(cartResult.CartItemDtos);
    }

    public void Dispose()
    {
        ShoppingCartDataStore.Reset();
    }
}