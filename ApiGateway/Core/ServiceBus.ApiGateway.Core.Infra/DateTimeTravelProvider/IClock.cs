using System;

namespace ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider
{
    public interface IClock
    {
        DateTime Now { get; }
    }
}
