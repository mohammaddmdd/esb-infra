namespace ServiceBus.ApiGateway.Core.Infra.Authentication
{
    public class Claim
    {
        public string ClaimValueTypes;
        public string Name { get; set; }
        public string AuthenticationType { get; set; }
        public bool IsAuthenticated { get; set; }
        public string Value { get; set; }
        public Claim(string key, string value)
        {
            Name = key;
            Value = value;
        }

        public Claim(string key, string value, string claimValueTypes)
        {
            Name = key;
            Value = value; 
            ClaimValueTypes = claimValueTypes;
        }

       
    }
}