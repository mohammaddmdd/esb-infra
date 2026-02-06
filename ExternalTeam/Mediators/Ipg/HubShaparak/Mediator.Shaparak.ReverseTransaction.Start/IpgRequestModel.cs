using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Shaparak.ReverseTransaction.Start
{
    public class IpgRequestModel
    {
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionId { get; set; }
    }

}
