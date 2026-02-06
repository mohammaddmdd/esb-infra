using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Switch.Login.Models
{
    public class OutputRequest
    {
        public string username { get; set; }
        public string password { get; set; }

        public static OutputRequest Create(string user, string pass)
        {
            return new OutputRequest
            {
                username = user,
                password = pass
            };
        }
    }    
}
