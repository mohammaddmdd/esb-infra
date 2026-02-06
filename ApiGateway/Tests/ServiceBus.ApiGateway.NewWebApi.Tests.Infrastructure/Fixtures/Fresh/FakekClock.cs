using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using System;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Fresh
{
    public class FakekClock : IClock
    {
        public DateTime CurrentDateTime { get; set; }

        public DateTime Now => CurrentDateTime;

        public FakekClock()
        {
            CurrentDateTime = DateTime.Now;
        }

        public FakekClock(DateTime dateTime)
        {
            CurrentDateTime = dateTime;
        }
    }
}
