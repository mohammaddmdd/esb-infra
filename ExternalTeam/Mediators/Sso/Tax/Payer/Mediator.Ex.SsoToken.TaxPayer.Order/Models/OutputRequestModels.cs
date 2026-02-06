namespace Mediator.Ex.SsoToken.TaxPayer.Order.Models
{
    public class OutputRequest
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string GrantType { get; set; }
        public string Scope { get; set; }
        internal static OutputRequest Create(string clientId,string clientSecret,string grantType,string scope)
        {
            if (string.IsNullOrWhiteSpace(clientId)|| string.IsNullOrWhiteSpace(clientSecret) || string.IsNullOrWhiteSpace(grantType) ||string.IsNullOrWhiteSpace(scope)) 
                return null;
            return new OutputRequest
            {
                ClientId = clientId,
                ClientSecret = clientSecret,
                GrantType = grantType,
                Scope = scope,
            };
        }
    }
}
