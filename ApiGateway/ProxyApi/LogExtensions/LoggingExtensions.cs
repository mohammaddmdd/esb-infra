using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProxyApi.LogExtensions
{
    public static class LoggingExtensions
    {
        private static readonly Action<ILogger, string, Exception> _manageQueueException;
        private static readonly Action<ILogger, string, Exception> _manageQueueInfo;
    }
}
