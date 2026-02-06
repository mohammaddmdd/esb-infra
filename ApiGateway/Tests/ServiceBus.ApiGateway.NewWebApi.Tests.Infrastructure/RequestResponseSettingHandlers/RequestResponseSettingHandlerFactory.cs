using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.RequestResponseSettingHandlers
{
    public partial class RequestResponseSettingHandlerFactory
    {
        public static IRequestResponseSettingHandler Create()
        {
            var cryptographyService = CryptographyServiceFactory.Create();
            var signatureUtil = new Mock<ISignatureUtil>().Object;
            var logger = new Mock<ILogger<RequestResponseSettingHandler>>().Object;

            return new MockRequestResponseSettingHandler(cryptographyService, signatureUtil, logger);
        }
    }
}
