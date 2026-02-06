using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class DataBaseClientModelBuilder 
    {
        private int _id = 5245;
        private string _publicKey = "<RSAKeyValue><Modulus>0K7g5+gbUG7HjzAbZd39W0m3g5CVQA/mTuUbiY44aOkDV9hVCVE2EI3FJAu7RdXq3YERTl+cKlqXL1nKbHnwNRJ3Y9sTcnYLYpr9/3l/NCenBqozW58OBg4uwbTWjMjJAUG28gTrw451KKGJZ+04285/2sPWpelTCYHcGDlIaG8NjpABACaovYdjer8vo1ZgYEAgXSjYrA4iCMn31815zwO16B2nn8mI5XnrBKIxymikW9USTG69EFBaRwxdZIosRcLwOucCUebDxsE31+8tZIXNqpvzUX2TLUIvktpM789QibSafkCSTjjxgZBbgYyDYhya6jRherWmRtp/gEsysw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private int _customerId = 8584;
        private string _cryptographyResponsePublicKey = "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
        private string _cryptographyRequestPrivateKey = string.Empty;
        private string _apiKey = "a98ceaf5-416d-42c0-ab46-f79c4d5d9a8b";
        private string _cIFNickname = "56456456";
        private string _cIFPassword = "3FF8C54BC5FAE30F7570CE35F79E26173B977157";
        private string _basicAuthUsername = "ali71";
        private string _basicAuthPassword = "40BD001563085FC35165329EA1FF5C5ECBDBBEEF";
        private string _basicAuthGateIndex = "شاخص";
        private string _basicAuthGateType = "نوع";
        private string _redirectAddresses = string.Empty;
        private int? _ardInvoiceVerificationTimeout = null;
        private string _name = "Ali_Test1400";
        private string _sharedSecret = string.Empty;
        private string _organizationCodes =  "0851" ;
        private string _validAccounts = "Mojaz";
        private string _sSOClientId = string.Empty;
        private string _mobileNumber = "09389045275";
        private string _cIFStaticPassword = "356A192B7913B04C54574D18C28D46E6395428AB";
        private List<StaticValue> _staticValues = new List<StaticValue>();

        
        public Client Build() 
        {
            return new Client()
            {
                Id = _id,
                PublicKey = _publicKey,
                ApiKey = _apiKey,
                ArdInvoiceVerificationTimeout = _ardInvoiceVerificationTimeout,
                BasicAuthGateIndex = _basicAuthGateIndex,
                BasicAuthGateType = _basicAuthGateType,
                BasicAuthPassword = _basicAuthPassword,
                BasicAuthUsername = _basicAuthUsername,
                CIFAuthNickname = _cIFNickname,
                CIFAuthPassword = _cIFPassword,
                CIFStaticPassword = _cIFStaticPassword,
                CryptographyResponsePublicKey = _cryptographyResponsePublicKey,
                CustomerId = _customerId,
                Enabled = true,
                MobileNumber = _mobileNumber,
                Name = _name,
                OrganizationCode = _organizationCodes,
                RedirectAddresses = _redirectAddresses,
                SharedSecret = _sharedSecret,
                SSOClientId = _sSOClientId,
                StaticValues = _staticValues,
                ValidAccounts = _validAccounts,
               

                ClientIps = null,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = 2,
                Subscriptions = null,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = 2,
                Version = 1,
                RegisterDate = DateTime.UtcNow,
                Customer = null,
            };
        }
    }
}
