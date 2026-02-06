using FakeItEasy;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.Cryptography;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.RequestResponseSettingHandlers
{
    internal class MockCryptographyService : CryptographyService
    {
        public MockCryptographyService(IAesCryptography aesCryptography,
            IRsaCryptography rsaCryptography) 
            : base(aesCryptography,
                  rsaCryptography,
                  A.Fake<ITripleDesCryptography>(),
                  A.Fake<ILogger<CryptographyService>>(),
                  A.Fake<ISwitchTripleDesCryptography>()) { }
    }
}
