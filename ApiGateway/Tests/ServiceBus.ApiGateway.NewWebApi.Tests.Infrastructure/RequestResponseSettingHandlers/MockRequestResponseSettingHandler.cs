using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.RequestResponseSettingHandlers
{
    public class MockRequestResponseSettingHandler : RequestResponseSettingHandler
    {
        public MockRequestResponseSettingHandler(ICryptographyService cryptographyService,
            ISignatureUtil signatureUtil, ILogger<RequestResponseSettingHandler> logger)
            : base(cryptographyService, signatureUtil, logger)
        {
        }
    }
}
