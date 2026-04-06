using Stores.Tests.Client.Dtos;

namespace Stores.Tests.Client.Interfaces;

public interface ICartService
{
    Task AddOrUpdateCartItemAsync(string productName, int quantity, CancellationToken cancellationToken = default);
    void RemoveCartItem(string productName, int quantity);
    CartDto GetCartDto();
}
