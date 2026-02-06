using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record TotalHeadersModel
    {

        public string Name { get; set; }
        public HeaderType Type { get; set; }
    }
}
