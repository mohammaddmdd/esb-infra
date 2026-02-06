namespace Mediator.Ex.IranianRanking.Gate.Models
{
    public class OutputRequest
    {
        public string Service { get; set; }
        public string Body { get; set; }
        public string IpAddress { get; set; }
        public CacheConfiguration CacheConfiguration { get; set; }
        public ClientData ClientData { get; set; }

        public static OutputRequest Create(string strInputRequest, 
            string service,
            string ipAddress, 
            CacheConfiguration cacheConfiguration, 
            ClientData clientData)
            => new OutputRequest
                {
                    Service = service,
                    Body = strInputRequest,
                    ClientData = clientData,
                    IpAddress = ipAddress,
                    CacheConfiguration = cacheConfiguration,
                };
    }
}