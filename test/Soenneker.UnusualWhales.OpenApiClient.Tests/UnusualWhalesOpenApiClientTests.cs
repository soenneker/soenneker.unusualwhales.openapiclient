using Soenneker.Tests.HostedUnit;

namespace Soenneker.UnusualWhales.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class UnusualWhalesOpenApiClientTests : HostedUnitTest
{
    public UnusualWhalesOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}
