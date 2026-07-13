using System.Text;
using System.Text.Json;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Configuration;
using ShopifyOAuthFunctionApp.Models;

namespace ShopifyOAuthFunctionApp.Services;

public class ShopifyOAuthService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly KeyVaultService _keyVault;

    public ShopifyOAuthService(
        HttpClient httpClient,
        IConfiguration configuration,
        KeyVaultService keyVault)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _keyVault = keyVault;
    }

    public async Task ExchangeCodeForToken(
        string code)
    {
        string shop =
            _configuration["Shopify:ShopName"];

        string clientId =
            _configuration["Shopify:ClientId"];

        string clientSecret =
            _configuration["Shopify:ClientSecret"];

        var payload = new
        {
            client_id = clientId,
            client_secret = clientSecret,
            code = code
        };

        var content =
            new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

        var response =
            await _httpClient.PostAsync(
                $"https://{shop}/admin/oauth/access_token",
                content);

        response.EnsureSuccessStatusCode();

        string result =
            await response.Content.ReadAsStringAsync();

        var tokenResponse =
            JsonSerializer.Deserialize
            <ShopifyTokenResponse>(result);

        await _keyVault.SaveToken(
            tokenResponse.access_token);
    }
}