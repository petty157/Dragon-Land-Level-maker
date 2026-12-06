#if UNITY_EDITOR
using SocialPoint.Network;

// Interface compatibility for packaged localization. No HTTP implementation or responses.
public sealed class DL_OfflineHttpClient : IHttpClient
{
    public string DefaultProxy { set { } }
    public event HttpRequestDelegate RequestSetup { add { } remove { } }
    public IHttpConnection Send(HttpRequest request, HttpResponseDelegate callback = null)
    {
        DL_PrivateRuntimeAudit.RejectNetwork("private IHttpClient.Send");
        return null; // RejectNetwork always throws before any transport is created.
    }
    public void Dispose() { }
}
#endif
