using Stores.Tests.Client.DataStore;
using Stores.Tests.Client.Dtos;
using Stores.Tests.Client.Interfaces;
using Stores.Tests.Server.Dtos;
using Stores.Tests.Server.Interfaces;

namespace Stores.Tests.Client.Services;

public class CartService : ICartService
{
    private readonly IPriceService _priceService;
    private const decimal _taxableAmountPercentage = 12.5m;

    public CartService(IPriceService priceService)
    {
        ArgumentNullException.ThrowIfNull(ShoppingCartDataStore.CartDto);
        _priceService = priceService ?? throw new ArgumentNullException(nameof(priceService));
    }

    public async Task AddOrUpdateCartItemAsync(string productName, int quantity, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentNullException.ThrowIfNull(ShoppingCartDataStore.CartDto);

        var shouldAddNewItemToCart = ShoppingCartDataStore.CartDto.CartItemDtos.Count == 0
                                     || !ShoppingCartDataStore.CartDto.CartItemDtos.ContainsKey(productName);

        if (shouldAddNewItemToCart)
        {
            await AddCartItemAsync(productName, quantity, cancellationToken);
        }
        else
        {
            UpdateCartItem(productName, quantity);
        }

        CalculateTotals();
    }

    public void RemoveCartItem(string productName, int quantity)
    {
        if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException(nameof(productName));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        ArgumentNullException.ThrowIfNull(ShoppingCartDataStore.CartDto);

        if (!ShoppingCartDataStore.CartDto.CartItemDtos.TryGetValue(productName, out var cartItem))
        {
            return;
        }

        if (quantity >= cartItem.Quantity)
        {
            ShoppingCartDataStore.CartDto.CartItemDtos.Remove(productName);
        }
        else
        {
            cartItem.Quantity -= quantity;
        }

        CalculateTotals();
    }

    public CartDto GetCartDto()
    {
        return ShoppingCartDataStore.CartDto;
    }

    private async Task AddCartItemAsync(string productName, int quantity, CancellationToken cancellationToken)
    {
        var price = await _priceService.GetPriceByProductNameAsync(productName, cancellationToken);

        if (price is not null)
        {
            var product = new ProductDto(productName, price);
            var cartItem = new CartItemDto(product, quantity);

            ShoppingCartDataStore.CartDto.CartItemDtos.Add(productName, cartItem);
        }
    }

    private void UpdateCartItem(string productName, int quantity)
    {
        var cartItem = ShoppingCartDataStore.CartDto.CartItemDtos[productName];
        cartItem.Quantity += quantity;
    }

    private void CalculateTotals()
    {
        var subTotal = ShoppingCartDataStore.CartDto.CartItemDtos
            .Sum(c => c.Value.ProductDto.PriceDto.Amount * c.Value.Quantity);

        ShoppingCartDataStore.CartDto.SubTotal = Math.Round(subTotal, 2, MidpointRounding.AwayFromZero);

        var taxPayable = subTotal * (_taxableAmountPercentage / 100m);
        ShoppingCartDataStore.CartDto.TaxPayable = Math.Round(taxPayable, 2, MidpointRounding.AwayFromZero);

        var total = subTotal + taxPayable;
        ShoppingCartDataStore.CartDto.Total = Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}