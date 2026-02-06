using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetOwnerAndSignerDeposit.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumberOrIBAN { get; set; }

    }
}
