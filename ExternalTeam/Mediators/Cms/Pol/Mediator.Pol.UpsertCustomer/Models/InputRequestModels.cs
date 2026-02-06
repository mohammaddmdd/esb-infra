using Newtonsoft.Json;
using System.ComponentModel;
using Mediator.Pol.UpsertCustomer.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Pol.UpsertCustomer.Models
{
    public interface IRequestBody { }
    public class InputRequest :IRequestBody
    {
        [Description("شناسه درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IbanNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ProviderType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TerminalType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ActionType { get; set; }

        public bool? IbanState { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItem>();
            if (ActionType == 4 && !IbanState.HasValue)
                errorList.Add(new ErrorItem { Code = 3064, ParamName = "IbanState", ParamPath = "IbanState" });
            if (errorList.Any())
                throw new MediatorException("IbanState Is Required", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
