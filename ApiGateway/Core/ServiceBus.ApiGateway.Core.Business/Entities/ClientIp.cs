
namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ClientIp
    {
        public int Id { get; set; }
        public string IpAddress { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public DateTime? ActiveFrom { get; set; }
        public DateTime? ActiveUntil { get; set; }
    }
}
