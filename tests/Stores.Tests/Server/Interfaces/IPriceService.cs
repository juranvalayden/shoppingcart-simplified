using Stores.Tests.Server.Dtos;

namespace Stores.Tests.Server.Interfaces;

public interface IPriceService
{
    Task<PriceDto?> GetPriceByProductNameAsync(string productName, CancellationToken cancellationToken = default);
}