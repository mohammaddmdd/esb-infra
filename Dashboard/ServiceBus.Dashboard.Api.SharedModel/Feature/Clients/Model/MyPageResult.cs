using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Feature.Clients.Models
{
    public class MyPageResult
    {
        public IEnumerable<ClientDTO> Items { get; set; }
        public long Total { get; set; }
    }
}
