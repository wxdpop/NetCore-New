using PXTNetCore.Kingdee.K3Client;
using System.Collections.Concurrent;
using System.Net;

namespace PXTNetCore.Kingdee;

public class K3Scoped
{
    public static K3CloudApiClient Client => GetK3CloudClient();
    public static CookieContainer Cookie => K3IOCServiceCollectionExtensions._cookie;
    public static IHttpClientFactory HttpFactory => K3IOCServiceCollectionExtensions.HttpClientFactory;
    private static K3CloudApiClient GetK3CloudClient()
    {
        var sugar = IocCallContext<K3CloudApiClient>.GetData("ERP_API");
        if (sugar == null)
        {
            var result = K3CloudHelper.GetNewK3cloudClient();
            IocCallContext<K3CloudApiClient>.SetData("ERP_API", result);
            return result;
        }
        else
        {
            return sugar;
        }
    }
}
public static class IocCallContext<T>
{
    static readonly ConcurrentDictionary<string, AsyncLocal<T>> state = new();
    public static void SetData(string name, T data) =>
        state.GetOrAdd(name, _ => new AsyncLocal<T>()).Value = data;
    public static T GetData(string name) =>
        state.TryGetValue(name, out AsyncLocal<T> data) ? data.Value : default;
}