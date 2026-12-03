using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace RailwayErp.MvvmDemo.Services;

public interface IPinnedHttpClientFactory
{
    HttpClient CreateClient();
    bool ValidateServerCertificate(X509Certificate2? certificate, SslPolicyErrors sslPolicyErrors);
}

// 6. Перевірка сертифіката сервера (Certificate Pinning) для захисту від MITM-атак
public class PinnedHttpClientFactory : IPinnedHttpClientFactory
{
    // Еталонний SHA-1/SHA-256 відбиток (thumbprint) сертифіката сервера RailwayErp
    private const string ExpectedThumbprint = "9F86D081884C7D659A2FEAA0C55AD015A3BF4F1B";

    public HttpClient CreateClient()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                ValidateServerCertificate(cert, sslPolicyErrors)
        };

        return new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.railwayerp.local/"),
            Timeout = TimeSpan.FromSeconds(10)
        };
    }

    public bool ValidateServerCertificate(X509Certificate2? certificate, SslPolicyErrors sslPolicyErrors)
    {
        if (certificate is null)
            return false;

        string actualThumbprint = certificate.GetCertHashString().Replace(":", string.Empty);
        return string.Equals(actualThumbprint, ExpectedThumbprint, StringComparison.OrdinalIgnoreCase);
    }
}
