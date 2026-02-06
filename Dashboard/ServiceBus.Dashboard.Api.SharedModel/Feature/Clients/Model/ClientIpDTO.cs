using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Model
{
    public class ClientIpDTO
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string IpAddress { get; set; }
		public DateTime? ActiveFrom { get; set; }
		public DateTime? ActiveUntil { get; set; }
	}
}
