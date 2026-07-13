using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;

namespace ShopifyOAuthFunctionApp.Functions;

public class ShopifyAuthorizeFunction
{
    private readonly IConfiguration _configuration;

    public ShopifyAuthorizeFunction(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [Function("ShopifyAuthorize")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(
            AuthorizationLevel.Anonymous,
            "get",
            Route = "shopify/authorize")]
        HttpRequestData req)
    {
        string shop = "scentair-tst.myshopify.com";

        string clientId = "7413a05101dcecbd6057c25dfc555e71";

        string redirectUri = "https://shopifyoauthfunctionapp-agchczg9a4a4dwgr.westus2-01.azurewebsites.net/api/shopify/callback?code=shopify";

        string scopes =
            "read_orders,write_orders,read_products";

        string state =
            Guid.NewGuid().ToString();

        string url =
            $"https://{shop}/admin/oauth/authorize" +
            $"?client_id={clientId}" +
            $"&scope={scopes}" +
            $"&redirect_uri={redirectUri}" +
            $"&state={state}";

        var response =
            req.CreateResponse();

        await response.WriteAsJsonAsync(new
        {
            AuthorizationUrl = url
        });

        return response;
    }
}