using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Core.Business.Options
{
    public class OAuthSettingOption
    {
        public string OAuth_ClientId { get; set; }
        public string OAuth_ClientSecret { get; set; }
        public string OAuth_ServerUrl { get; set; }
        public string OAuth_Scope { get; set; }

        public void Set(OAuthSettingOption oAuthSettingOption)
        {
            OAuth_ClientId = oAuthSettingOption.OAuth_ClientId;
            OAuth_ClientSecret = oAuthSettingOption.OAuth_ClientSecret;
            OAuth_Scope = oAuthSettingOption.OAuth_Scope;
            OAuth_ServerUrl = oAuthSettingOption.OAuth_ServerUrl;
        }
    }
}
