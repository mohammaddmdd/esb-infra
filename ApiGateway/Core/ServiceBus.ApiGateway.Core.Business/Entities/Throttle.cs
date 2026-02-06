using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Throttle
    {
        public Throttle()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public string Data { get; set; }
        public DateTime? DateTime { get; set; }
    }
}
