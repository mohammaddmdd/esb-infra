using Moq;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.RequestResponseSettingHandlers
{
    public partial class CryptographyServiceFactory
    {
        public static ICryptographyService Create()
        {
            var aesCryptography = new Mock<IAesCryptography>().Object;
            var rsaCryptography = new Mock<IRsaCryptography>().Object;

            return new MockCryptographyService(aesCryptography, rsaCryptography);
        }
    }
}
