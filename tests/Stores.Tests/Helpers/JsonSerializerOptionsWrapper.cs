namespace Stores.Tests.Helpers;

public class JsonSerializerOptionsWrapper
{
    public JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
    {
        DefaultBufferSize = 10
    };
}