using Microsoft.Extensions.DependencyInjection;
using Polly;
using System.Net;

namespace PXTNetCore.Kingdee
{
    public static class K3IOCServiceCollectionExtensions
    {
        internal static K3Config Configs;
        internal static readonly CookieContainer _cookie = new();
        internal static IHttpClientFactory HttpClientFactory;
        public static void AddK3Sugar(this IServiceCollection server, K3Config config)
        {
            Configs = config;
            server.AddDefaultHttpClient(_cookie);
            HttpClientFactory = server.BuildServiceProvider().GetService<IHttpClientFactory>();
        }
    }


    public static class DefaultHttpClientExtensions
    {
        public static IHttpClientBuilder AddDefaultHttpClient(this IServiceCollection services, CookieContainer _cookie = default)
        {
            if (services is null)
            {
                throw new ArgumentNullException(nameof(services));
            }
            return services.AddHttpClient("ERP_API", client =>
            {
                client.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate");
            }).ConfigurePrimaryHttpMessageHandler((sp) =>
            {
                HttpClientHandler handler = new()
                {
                    CookieContainer = _cookie,
                    Proxy = WebRequest.DefaultWebProxy,
                    AutomaticDecompression = DecompressionMethods.Deflate | DecompressionMethods.GZip
                };
                return handler;
            }).AddTransientHttpErrorPolicy(policyBuilder =>
                       policyBuilder.WaitAndRetryAsync(3, retryNumber => TimeSpan.FromMilliseconds(600))
             );
        }
    }
}
