
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.FixtureSetup.RequestCacheHandlers
{
    public class MockRequestCacheHandler : RequestCacheHandler
    {
        public MockRequestCacheHandler(IRequestManager requestManager,
            ILogger<RequestCacheHandler> logger)
            : base(requestManager, logger)
        {
        }
    }
}
