using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure
{
    public class ClientModelBuilder
    {
        #region properties & constructors

        private int _id= 5245;
        private string _publicKey = "<RSAKeyValue><Modulus>0K7g5+gbUG7HjzAbZd39W0m3g5CVQA/mTuUbiY44aOkDV9hVCVE2EI3FJAu7RdXq3YERTl+cKlqXL1nKbHnwNRJ3Y9sTcnYLYpr9/3l/NCenBqozW58OBg4uwbTWjMjJAUG28gTrw451KKGJZ+04285/2sPWpelTCYHcGDlIaG8NjpABACaovYdjer8vo1ZgYEAgXSjYrA4iCMn31815zwO16B2nn8mI5XnrBKIxymikW9USTG69EFBaRwxdZIosRcLwOucCUebDxsE31+8tZIXNqpvzUX2TLUIvktpM789QibSafkCSTjjxgZBbgYyDYhya6jRherWmRtp/gEsysw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
        private int _customerId = 8584;
        private string _cryptographyResponsePublicKey= "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
        private string _cryptographyRequestPrivateKey = string.Empty;
        private string _apiKey = "a98ceaf5-416d-42c0-ab46-f79c4d5d9a8b";
        private string _cIFNickname="56456456";
        private string _cIFPassword= "3FF8C54BC5FAE30F7570CE35F79E26173B977157";
        private string _basicAuthUsername="ali71";
        private string _basicAuthPassword= "40BD001563085FC35165329EA1FF5C5ECBDBBEEF";
        private string _basicAuthGateIndex = "شاخص";
        private string _basicAuthGateType ="نوع";
        private string _redirectAddresses = string.Empty;
        private int? _ardInvoiceVerificationTimeout = null;
        private string _name= "Ali_Test1400";
        private string _sharedSecret =  string.Empty;
        private List<string> _organizationCodes = new List<string>() { "0851" };
        private string _validAccounts= "Mojaz";
        private string _sSOClientId = string.Empty;
        private string _mobileNumber="09389045275";
        private string _cIFStaticPassword= "356A192B7913B04C54574D18C28D46E6395428AB";
        private List<StaticValueModel> _staticValues = new List<StaticValueModel>();

        #endregion

        #region method

        public ClientModelBuilder WithId(int id)
        {
            _id = id;
            return this;
        }

        public ClientModelBuilder WithPublicKey(string publicKey)
        {
            _publicKey = publicKey;
            return this;
        }

        public ClientModelBuilder WithCustomerId(int customerId)
        {
            _customerId = customerId;
            return this;
        }

        public ClientModelBuilder WithCryptographyResponsePublicKey(string cryptographyResponsePublicKey)
        {
            _cryptographyResponsePublicKey = cryptographyResponsePublicKey;
            return this;
        }

        public ClientModelBuilder WithCryptographyRequestPrivateKey(string cryptographyRequestPrivateKey)
        {
            _cryptographyRequestPrivateKey = cryptographyRequestPrivateKey;
            return this;
        }

        public ClientModelBuilder WithApiKey(string apiKey)
        {
            _apiKey = apiKey;
            return this;
        }

        public ClientModelBuilder WithCIFNickname(string cIFNickname)
        {
            _cIFNickname = cIFNickname;
            return this;
        }

        public ClientModelBuilder WithCIFPassword(string cIFPassword)
        {
            _cIFPassword = cIFPassword;
            return this;
        }

        public ClientModelBuilder WithBasicAuthUsername(string basicAuthUsername)
        {
            _basicAuthUsername = basicAuthUsername;
            return this;
        }

        public ClientModelBuilder WithBasicAuthPassword(string basicAuthPassword)
        {
            _basicAuthPassword = basicAuthPassword;
            return this;
        }

        public ClientModelBuilder WithBasicAuthGateIndex(string basicAuthGateIndex)
        {
            _basicAuthGateIndex = basicAuthGateIndex;
            return this;
        }

        public ClientModelBuilder WithBasicAuthGateType(string basicAuthGateType)
        {
            _basicAuthGateType = basicAuthGateType;
            return this;
        }

        public ClientModelBuilder WithRedirectAddresses(string redirectAddresses)
        {
            _redirectAddresses = redirectAddresses;
            return this;
        }

        public ClientModelBuilder WithArdInvoiceVerificationTimeout(int ardInvoiceVerificationTimeout)
        {
            _ardInvoiceVerificationTimeout = ardInvoiceVerificationTimeout;
            return this;
        }

        public ClientModelBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public ClientModelBuilder WithSharedSecret(string sharedSecret)
        {
            _sharedSecret = sharedSecret;
            return this;
        }

        public ClientModelBuilder WithOrganizationCodes(List<string> organizationCodes)
        {
            _organizationCodes = organizationCodes;
            return this;
        }

        public ClientModelBuilder WithStaticValues(List<StaticValueModel> staticValues)
        {
            _staticValues = staticValues;
            return this;
        }

        public ClientModelBuilder WithValidAccounts(string validAccounts)
        {
            _validAccounts = validAccounts;
            return this;
        }

        public ClientModelBuilder WithSSOClientId(string sSOClientId)
        {
            _sSOClientId = sSOClientId;
            return this;
        }

        public ClientModelBuilder WithMobileNumber(string mobileNumber)
        {
            _mobileNumber = mobileNumber;
            return this;
        }

        public ClientModelBuilder WithCIFStaticPassword(string cIFStaticPassword)
        {
            _cIFStaticPassword = cIFStaticPassword;
            return this;
        }


        public ClientModel Build()
        {
            return new ClientModel
            {
                ApiKey = _apiKey,
                ArdInvoiceVerificationTimeout = _ardInvoiceVerificationTimeout,
                BasicAuthGateIndex = _basicAuthGateIndex,
                BasicAuthGateType = _basicAuthGateType,
                BasicAuthPassword = _basicAuthPassword,
                BasicAuthUsername = _basicAuthUsername,
                CIFNickname = _cIFNickname,
                CIFPassword = _cIFPassword,
                CIFStaticPassword = _cIFStaticPassword,
                CryptographyRequestPrivateKey = _cryptographyRequestPrivateKey,
                CryptographyResponsePublicKey = _cryptographyResponsePublicKey,
                CustomerId = _customerId,
                Id = _id,
                MobileNumber = _mobileNumber,
                Name = _name,
                OrganizationCodes = _organizationCodes,
                PublicKey = _publicKey,
                RedirectAddresses = _redirectAddresses,
                SharedSecret = _sharedSecret,
                StaticValues = _staticValues,
                ValidAccounts = _validAccounts,
                SSOClientId = _sSOClientId
            };
        }

        #endregion
    }
}
