using Stores.Tests.Client.Dtos;
using Stores.Tests.Server.Dtos;
using Stores.Tests.Server.Interfaces;

namespace Stores.Tests.TestHelpers;

public static class CartServiceTestHelpers
{
    public static void SetupPriceServiceMock(Mock<IPriceService> priceServiceMock, string productName, PriceDto? price)
    {
        priceServiceMock
            .Setup(x => x.GetPriceByProductNameAsync(productName, It.IsAny<CancellationToken>()))
            .ReturnsAsync(price);
    }

    public static void AssertCartTotals(CartDto cartResult, decimal expectedSubtotal, decimal expectedTax, decimal expectedTotal)
    {
        Assert.Equal(expectedSubtotal, cartResult.SubTotal);
        Assert.Equal(expectedTax, cartResult.TaxPayable);
        Assert.Equal(expectedTotal, cartResult.Total);
    }
}