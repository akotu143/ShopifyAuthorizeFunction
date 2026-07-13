namespace ShopifyOAuthFunctionApp.Models
{
    public class ShopifySettings
    {
        public string ShopName { get; set; }

        public string ClientId { get; set; }

        public string ClientSecret { get; set; }

        public string RedirectUri { get; set; }
    }
}