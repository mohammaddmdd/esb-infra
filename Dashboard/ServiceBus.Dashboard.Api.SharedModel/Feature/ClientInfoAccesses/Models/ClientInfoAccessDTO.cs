using System;

namespace ServiceBus.Dashboard.Feature.ClientInfoAccesses.Models
{
    
    public class ClientInfoAccessDTO
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Ip { get; set; }
        public string GateType { get; set; }
        public string Access { get; set; }

    }
}