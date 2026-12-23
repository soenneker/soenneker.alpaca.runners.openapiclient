using Soenneker.Tests.HostedUnit;

namespace Soenneker.Alpaca.Runners.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class AlpacaOpenApiClientRunnerTests : HostedUnitTest
{
    public AlpacaOpenApiClientRunnerTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}
