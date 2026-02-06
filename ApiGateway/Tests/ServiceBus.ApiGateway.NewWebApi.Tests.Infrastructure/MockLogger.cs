using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class MockLogger
    {
        public static ILogger<T> Initialize<T>() where T : class
        {

            var logger = new Mock<ILogger<T>>().Object;
            return (ILogger<T>)logger;
        }
    }
}
