using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.ModernBanking.BeneficiaryAgents.Models
{
    public class InputRequestModel
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }
    }
}
