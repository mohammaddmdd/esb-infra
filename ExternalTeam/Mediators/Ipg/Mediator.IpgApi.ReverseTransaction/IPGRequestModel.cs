using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.IpgApi.ReverseTransaction
{
    public class IPGRequestModel
    {
        public string TransactionId { get; set; }
    }

}
