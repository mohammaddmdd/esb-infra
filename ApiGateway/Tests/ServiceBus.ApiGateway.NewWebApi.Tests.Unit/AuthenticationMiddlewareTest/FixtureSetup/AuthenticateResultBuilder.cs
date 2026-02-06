using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.Authentication;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Shared;

namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.AuthenticationMiddlewareTest.FixtureSetup
{
    internal class AuthenticateResultBuilder
    {
        private Claim ClientId = new Claim("ClientId", "123");
        private Claim ApiKey = new Claim("ApiKey", "123");
        
        //public AuthenticateResultBuilder WithClientIdClaim(Claim claim)
        //{
        //    this.ClientId = claim;
        //    return this;
        //}
        
        //public AuthenticateResultBuilder WithApiKeyClaim(Claim claim)
        //{
        //    this.ApiKey = claim;
        //    return this;
        //}

        public AuthenticateResult BuildSuccess()
        {
            List<Claim> claims = new List<Claim>() { ClientId, ApiKey};
            var claimIdentity = new ClaimIdentity(claims);
            var claimPrincipal = new ClaimPrincipal()
            {
                Identities = new List<ClaimIdentity>() { claimIdentity }
            };

            var ticket = new AuthenticationTicket(claimPrincipal, string.Empty) { Properties = new AuthenticationProperties() };

            return AuthenticateResult.Success(ticket, new ClientModel() { Ips = new List<string> { ValidValues.Ip2} });
        }

        public AuthenticateResult BuildFailed(string errorMessage, string errorCode, string logMessage)
        {
            return AuthenticateResult.Fail(
                "someFailMessage",
                new AuthenticationProperties(new Dictionary<string, string>() {
                    { "ErrorMessage", "someErrorMessage" },
                    { "ErrorCode", "someErrorCode" },
                    { "LogMessage", "someLogMessage" } }));
        }
    }
}
