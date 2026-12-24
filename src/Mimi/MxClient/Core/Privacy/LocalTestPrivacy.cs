
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Privacy;

public static class LocalTestPrivacy

{
    // This source-built test edition deliberately has no environment/config override.
    public static bool OperatorServicesDisabled => true;
    public const string DisabledMessage = "本地测试模式：运营方联网服务已关闭";
}

// Only operator-service clients use this transport. Official game clients keep theirs.
internal sealed class OperatorServiceHttpClient : HttpClient
{
    public OperatorServiceHttpClient() : this(new HttpClientHandler()) { }
    public OperatorServiceHttpClient(HttpMessageHandler handler) : base(new BlockedServiceHandler(handler)) { }

    private sealed class BlockedServiceHandler : DelegatingHandler
    {
        public BlockedServiceHandler(HttpMessageHandler inner) : base(inner) { }

        protected override HttpResponseMessage Send(HttpRequestMessage request, CancellationToken cancellationToken)
            => throw new HttpRequestException(LocalTestPrivacy.DisabledMessage);

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromException<HttpResponseMessage>(new HttpRequestException(LocalTestPrivacy.DisabledMessage));
    }
}
