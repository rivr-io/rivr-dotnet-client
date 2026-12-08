using System.Net;
using Microsoft.Extensions.Caching.Memory;
using Rivr.Core.Models;
using Shouldly;

namespace Rivr.Test;

public class ForbiddenWithoutBodyTests
{
    [Test]
    public async Task A403WithoutBody_ThrowsForbiddenException()
    {
        // A bare 403 has no JSON to read. It is still a ForbiddenException, not a deserialisation error.
        var client = new Client(
            new HttpClient(new MockHttpMessageHandler()),
            new HttpClient(new MockHttpMessageHandler(expectedResponse: null, expectedStatusCode: HttpStatusCode.Forbidden)),
            new Config(clientId: "clientId", clientSecret: "clientSecret"),
            new MemoryCache(new MemoryCacheOptions()));

        await Should.ThrowAsync<ForbiddenException>(() => client.GetHealthAsync());
    }
}
