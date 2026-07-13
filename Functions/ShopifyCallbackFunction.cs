using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using ShopifyOAuthFunctionApp.Services;

namespace ShopifyOAuthFunctionApp.Functions;

public class ShopifyCallbackFunction
{
    private readonly ShopifyOAuthService _service;

    public ShopifyCallbackFunction(
        ShopifyOAuthService service)
    {
        _service = service;
    }

    [Function("ShopifyCallback")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(
            AuthorizationLevel.Anonymous,
            "get",
            Route = "shopify/callback")]
        HttpRequestData req)
    {
        string code =
            System.Web.HttpUtility
            .ParseQueryString(req.Url.Query)
            ["code"];

        await _service.ExchangeCodeForToken(code);

        var response =
            req.CreateResponse(
                System.Net.HttpStatusCode.OK);

        await response.WriteStringAsync(
            "Token Stored Successfully");

        return response;
    }
}