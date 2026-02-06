using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum AuthenticationSchema : byte
    {
        [Description("بدون احراز هویت")] NoAuth = 0,
        [Description("امضای دیجیتال")] DigitalSignature = 1,
        [Description("توکن")] JwtToken = 2,
        [Description("CIF")] CIF = 3,
        [Description("Basic")] Basic = 4,
        [Description("HttpBasicAuthenticationVer01")] HttpBasicAuthenticationVer01 = 5,
        [Description("HttpBasicAuthenticationVer02")] HttpBasicAuthenticationVer02 = 6,
        [Description("ClientIp")] ClientIp = 7
    }
}