using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Sso;

public class SsoConfigurationDto
{
    public string SsoUrl { get; set; }
    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public string Scope { get; set; }
    public int Timeout { get; set; }
    public void Set(SsoConfigurationDto ssoConfigurationDto)
    {
        SsoUrl = ssoConfigurationDto.SsoUrl;
        ClientId = ssoConfigurationDto.ClientId;
        ClientSecret = ssoConfigurationDto.ClientSecret;
        Scope = ssoConfigurationDto.Scope;
        Timeout = ssoConfigurationDto.Timeout;
    }
}
