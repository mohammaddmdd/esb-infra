using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Cbi.PolPay.Pain012.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Cbi.PolPay.Pain012.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MessageIdentification { get; set; }

        public string CreationDateTime { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DebtorBic { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OriginalMessageIdentification { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OriginalMessageIdentificationName { get; set; }

        public string OriginalCreationDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool Accepted { get; set; }
        
        public string RejectCode { get; set; }
        
        public string DescriptionRejectCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OriginalMessageRequestId { get; set; }

        public void Validate()
        {
            var errors = new List<ErrorItem>();
            
            if (string.IsNullOrWhiteSpace(CreationDateTime))
            {
                var errorCode = CreationDateTime is null
                ? RsCodeType.WrongInputParameters
                : RsCodeType.RequiredParameterIsNotEntered;

                errors.Add(new ErrorItem
                {
                    Code = (int)errorCode,
                    ParamName = nameof(CreationDateTime),
                    ParamPath = nameof(CreationDateTime)
                });
            }

            if (string.IsNullOrWhiteSpace(OriginalCreationDateTime))
            {
                var errorCode = OriginalCreationDateTime is null
                ? RsCodeType.WrongInputParameters
                : RsCodeType.RequiredParameterIsNotEntered;

                errors.Add(new ErrorItem
                {
                    Code = (int)errorCode,
                    ParamName = nameof(OriginalCreationDateTime),
                    ParamPath = nameof(OriginalCreationDateTime)
                });
            }

            if (errors.AnyNotNull())
                throw new MediatorException("DateTime Params Required", (int)RsCodeType.WrongInputParameters, errors);
        }
    }
}
