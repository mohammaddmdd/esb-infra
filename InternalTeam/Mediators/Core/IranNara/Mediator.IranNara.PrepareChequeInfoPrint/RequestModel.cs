using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;


namespace Mediator.IranNara.PrepareChequeInfoPrint
{
    public class RequestModel
    {
        [Description("کد شعبه متولی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }
    }
}
