using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class ClientAccount
    {
        public int Id { get; set; }
        public string AccountNo { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
    }
}
