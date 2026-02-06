using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Validators
{
    public static class ClientModelComparator 
    {
        public static bool IsEqual(this ClientModel actual , ClientModel expected)
        {
            return actual.Id == expected.Id &&
                    actual.ApiKey == expected.ApiKey &&
                    actual.ArdInvoiceVerificationTimeout == expected.ArdInvoiceVerificationTimeout &&
                    actual.BasicAuthGateIndex == expected.BasicAuthGateIndex &&
                    actual.BasicAuthGateType == expected.BasicAuthGateType &&
                    actual.BasicAuthPassword == expected.BasicAuthPassword &&
                    actual.BasicAuthUsername == expected.BasicAuthUsername &&
                    actual.CIFNickname == expected.CIFNickname &&
                    actual.CIFStaticPassword == expected.CIFStaticPassword &&
                    actual.CIFPassword == expected.CIFPassword &&
                    actual.CryptographyRequestPrivateKey == expected.CryptographyRequestPrivateKey &&
                    actual.CryptographyResponsePublicKey == expected.CryptographyResponsePublicKey &&
                    actual.CustomerId == expected.CustomerId &&
                    actual.MobileNumber == expected.MobileNumber &&
                    actual.Name == expected.Name &&
                    actual.OrganizationCodes == expected.OrganizationCodes &&
                    actual.PublicKey == expected.PublicKey &&
                    actual.RedirectAddresses == expected.RedirectAddresses &&
                    actual.SharedSecret == expected.SharedSecret &&
                    actual.SSOClientId == expected.SSOClientId &&
                    actual.StaticValues == expected.StaticValues &&
                    actual.ValidAccounts == expected.ValidAccounts;
        }
    }
}
