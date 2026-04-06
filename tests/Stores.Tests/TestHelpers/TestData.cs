using Stores.Tests.Server.Dtos;
using Stores.Tests.TestHelpers.Results;

namespace Stores.Tests.TestHelpers;

public static class TestData
{
    private static readonly List<SuccessfulExpectedResult> ExpectedSuccessResults =
    [
        new("cheerios", 3, new PriceDto("Cheerios", 8.43m)),
        new("cornflakes", 2, new PriceDto("Corn Flakes", 2.52m)),
        new("frosties", 1, new PriceDto("Frosties", 4.99m)),
        new("shreddies", 4, new PriceDto("Shreddies", 4.68m)),
        new("weetabix", 1, new PriceDto("Weetabix", 9.98m))
    ];

    private static readonly List<FailureExpectedResult> ExpectedFailureResults =
    [
        new("futurelife"),
        new("")                
    ];

    public static IEnumerable<SuccessfulExpectedResult> GetSuccessfulExpectedResults()
        => ExpectedSuccessResults;

    public static IEnumerable<FailureExpectedResult> GetFailureExpectedTestResults()
        => ExpectedFailureResults;

    public static IEnumerable<object[]> ExpectedResultsForSuccessfulTests()
        => ExpectedSuccessResults.Select(r => new object[] { r });
}