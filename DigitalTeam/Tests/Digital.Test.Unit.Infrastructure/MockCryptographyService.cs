using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.Cryptography;
using System;

namespace Digital.Test.Unit.Infrastructure
{
    public class MockCryptographyService : CryptographyService
    {
        public MockCryptographyService(IAesCryptography aesCryptography, IRsaCryptography rsaCryptography, ITripleDesCryptography tripleDesCryptography, ILogger<CryptographyService> logger, ISwitchTripleDesCryptography switchTripleDesCryptography) : base(aesCryptography, rsaCryptography, tripleDesCryptography, logger, switchTripleDesCryptography)
        {
        }


        //public MockCryptographyService(IAesCryptography aesCryptography, IRsaCryptography rsaCryptography)
        //    : base(aesCryptography, rsaCryptography)
        //{
        //}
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
