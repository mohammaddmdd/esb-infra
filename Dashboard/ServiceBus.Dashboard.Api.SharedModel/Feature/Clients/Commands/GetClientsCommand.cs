using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Clients.Commands
{
    public class GetClientsCommand
    {
        public int? CustomerId { get; set; }
        public string ApiKey { get; set; }
        public string ClientName { get; set; }
        public bool? FetchTotal { get; set; }
    }
}