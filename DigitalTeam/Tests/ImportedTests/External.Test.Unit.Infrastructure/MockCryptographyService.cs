using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.Cryptography;
using System;

namespace External.Test.Unit.Infrastructure
{
    public class MockCryptographyService : CryptographyService
    {


        public MockCryptographyService(IAesCryptography aesCryptography, IRsaCryptography rsaCryptography)
            : base(aesCryptography, rsaCryptography)
        {
        }
        //public static CryptographyService Initialize()
        //{
        //    return new CryptographyService(new MockAesCryptography(), new MockRsaCryptography());
        //}

        internal static HarimCryptographyService Initialize()
        {
           return new HarimCryptographyService(new MockHarimAesCryptography(), new MockHarimRsaCryptography(), new MockHarimLogger(), new MockHttpClientFactory());
        }
    }

}
