namespace Stores.Tests.TestHelpers.Results;

public class FailureExpectedResult(string? productName = null)
{
    public string? ProductName { get; } = productName;
    public string Endpoint { get; } = $"/dummy-api/{productName}.json";
    public StringContent StringContent { get; } = new("{}", Encoding.UTF8, "application/json");
}