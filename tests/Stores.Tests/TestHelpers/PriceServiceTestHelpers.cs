using RichardSzalay.MockHttp;
using Stores.Tests.Server.Dtos;
using Stores.Tests.TestHelpers.Results;

namespace Stores.Tests.TestHelpers;

public static class PriceServiceTestHelpers
{
    public static void SetupMockClient(MockHttpMessageHandler handlerMock, 
        Mock<IHttpClientFactory> httpClientFactoryMock,
        string endpoint,
        StringContent stringContent,
        HttpStatusCode httpStatusCode = HttpStatusCode.OK)
    {
        handlerMock
            .When(endpoint)
            .Respond(httpStatusCode, stringContent);

        httpClientFactoryMock
            .Setup(x => x.CreateClient(StoreConstants.ClientName))
            .Returns(new HttpClient(handlerMock)
            {
                BaseAddress = new Uri(StoreConstants.BaseUrl)
            });
    }

    public static void AssertSuccess(PriceDto? actualResult, SuccessfulExpectedResult expectedResult)
    {
        Assert.NotNull(actualResult);
        Assert.Equal(expectedResult.PriceDto.Title, actualResult.Title);
        Assert.Equal(expectedResult.PriceDto.Amount, actualResult.Amount);
    }

    public static void AssertFailure(PriceDto? actualResult)
    {
        Assert.Null(actualResult);
    }
}