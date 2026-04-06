namespace Stores.Tests.Client.Dtos;

public class CartDto
{
    public decimal SubTotal { get; set; }
    public decimal TaxPayable { get; set; }
    public decimal Total { get; set; }

    public Dictionary<string, CartItemDto> CartItemDtos { get; set; } = new();
}
