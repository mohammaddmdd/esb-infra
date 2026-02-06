using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.TransferSatnaRequest
{
    public class ConfigModel
    {
        public string   ApiKey { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Branch { get; set; }

    }
}
