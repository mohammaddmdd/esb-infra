using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.Cryptography;
using System;

namespace External.Test.Unit.Infrastructure
{
    internal class MockHarimLogger : ILogger<HarimCryptographyService>
    {
        public IDisposable BeginScope<TState>(TState state)
        {
            throw new NotImplementedException();
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            throw new NotImplementedException();
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            throw new NotImplementedException();
        }
    }
}