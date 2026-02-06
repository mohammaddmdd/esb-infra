using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.AuthorizeWithSign.Order.Models.ResultModels.HandShakeResultModels
{
    public class HandShakeResultData
    {
        public string Algorithm { get; set; }

        public ResultDataClient Client { get; set; }

        public ResultDataDevice Device { get; set; }

        public long? ExpiresIn { get; set; }

        public string KeyFormat { get; set; }

        public string KeyId { get; set; }

        public string PublicKey { get; set; }
    }

    public class ResultDataClient
    {
        public bool? Active { get; set; }

        public List<string> AllowedGrantTypes { get; set; }

        public List<string> AllowedRedirectUris { get; set; }

        public List<string> AllowedScopes { get; set; }

        public bool? CaptchaEnabled { get; set; }

        public string ClientId { get; set; }

        public string Icon { get; set; }

        public long? Id { get; set; }

        public string LoginUrl { get; set; }

        public string Name { get; set; }

        public bool? PkceEnabled { get; set; }

        public List<string> Roles { get; set; }

        public bool? SignupEnabled { get; set; }

        public string SupportNumber { get; set; }

        public bool? TwoFaEnabled { get; set; }

        public string Url { get; set; }

        public long? UserId { get; set; }
    }

    public class ResultDataDevice
    {
        public string AppVersion { get; set; }

        public bool? Current { get; set; }

        public long? Id { get; set; }

        public string Ip { get; set; }

        public string Language { get; set; }

        public long? LastAccessTime { get; set; }

        public ResultDataLocation Location { get; set; }

        public string Name { get; set; }

        public string Os { get; set; }

        public string OsVersion { get; set; }

        public string Uid { get; set; }
    }

    public class ResultDataLocation
    {
        public long? Lat { get; set; }

        public long? Lon { get; set; }

        public string CountryCode { get; set; }

        public string Name { get; set; }
    }
}
