using Stores.Tests.Server.Dtos;

namespace Stores.Tests.Client.Dtos;

public class CartItemDto
{
    public ProductDto ProductDto { get; set; }
    public int Quantity { get; set; }

    public CartItemDto(ProductDto productDto, int quantity)
    {
        ProductDto = productDto;
        Quantity = quantity;
    }
}