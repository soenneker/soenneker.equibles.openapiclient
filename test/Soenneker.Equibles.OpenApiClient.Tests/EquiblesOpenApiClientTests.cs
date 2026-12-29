using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.Kiota.Serialization.Json;
using Soenneker.Equibles.OpenApiClient.Models;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Equibles.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class EquiblesOpenApiClientTests : HostedUnitTest
{
    public EquiblesOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task ReadsBothMarketStatusShapes()
    {
        static MarketStatusResponse? Parse(string json) =>
            new JsonParseNode(JsonElement.Parse(json)).GetObjectValue(MarketStatusResponse.CreateFromDiscriminatorValue);

        var single = Parse("""{"isOpen":true}""");
        var multiple = Parse("""{"data":[{"market":"US"}]}""");
        await Assert.That(single?.IsOpen).IsEqualTo(true);
        await Assert.That(multiple?.Data?[0].Market).IsEqualTo("US");
    }
}

