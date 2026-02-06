namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ClientIpModel
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string IpAddress { get; set; }
		public DateTime? ActiveFrom { get; set; }
		public DateTime? ActiveUntil { get; set; }
	}

}
