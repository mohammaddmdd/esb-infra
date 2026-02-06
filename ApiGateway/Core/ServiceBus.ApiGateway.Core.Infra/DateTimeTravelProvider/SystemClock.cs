using System;

namespace ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider
{
    public class SystemClock : IClock
    {
        public DateTime Now => DateTime.Now;
    }
}
