using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Options
{
    public class JwtSettingOptions
    {
        public string JwtKey { get; set; }
        public string JwtIssuer { get; set; }
        public string JwtAudience { get; set; }
        public double JwtExpireMinutes { get; set; }
        public string JwtEncryptkey { get; set; }
        public int JwtNotBeforeMinutes { get; set; }
        public string Sso_Url { get; set; }
        public string Sso_Jwks { get; set; }


		public void Set(JwtSettingOptions jwtSettingOptions)
        {
            JwtKey = jwtSettingOptions.JwtKey;
            JwtIssuer = jwtSettingOptions.JwtIssuer;
            JwtAudience = jwtSettingOptions.JwtAudience;
            JwtExpireMinutes = jwtSettingOptions.JwtExpireMinutes;
            JwtEncryptkey = jwtSettingOptions.JwtEncryptkey;
            JwtNotBeforeMinutes = jwtSettingOptions.JwtNotBeforeMinutes;
            Sso_Url = jwtSettingOptions.Sso_Url;
            Sso_Jwks = jwtSettingOptions.Sso_Jwks;
        }
    }
}
