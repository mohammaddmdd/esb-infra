using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Sayad.DeactivateBaseIBAN
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>1128;Length(:26)=>1349")]
        public string IBAN { get; set; }

        internal void ValidateModel()
        {
            if (!IBAN.Remove(0, 2).All(char.IsDigit) || !IBAN.ToLower().StartsWith("ir"))
                throw new MediatorException("InvalidRequestModel", 1038, new List<ErrorItem> { new ErrorItem { Code = 1128, ParamPath = "IBAN", ParamName = "IBAN" } });
        }
    }
}
