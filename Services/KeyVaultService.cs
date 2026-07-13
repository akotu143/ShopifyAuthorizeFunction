using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;

namespace ShopifyOAuthFunctionApp.Services;

public class KeyVaultService
{
    private readonly SecretClient _client;

    public KeyVaultService(
        IConfiguration configuration)
    {
        //var a =new Uri(System.Environment.GetEnvironmentVariable("KeyVaultUrl"));
        var a = System.Environment.GetEnvironmentVariable("KeyVaultUrl");

        _client = new SecretClient(
            new Uri(configuration["KeyVaultUrl"]),
            new DefaultAzureCredential());
    }

    public async Task SaveToken(string token)
    {
        await _client.SetSecretAsync(
            "ShopifyAccessToken",
            token);
    }
}