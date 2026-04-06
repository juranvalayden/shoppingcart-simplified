using Stores.Tests.Client.Dtos;

namespace Stores.Tests.Client.DataStore;

public static class ShoppingCartDataStore
{
    public static CartDto CartDto { get; } = new();

    public static void Reset()
    {
        CartDto.CartItemDtos.Clear();
    }
}