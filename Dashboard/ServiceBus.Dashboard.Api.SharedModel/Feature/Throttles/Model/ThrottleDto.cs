using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Throttles.Model
{
    public class ThrottleDto
    {
        public Guid Guid { get; set; }
        public DateTime? DateTime { get; set; }
    }
}
