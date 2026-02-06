using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Cbi.PolPay.Pain002.Shared;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Linq;
using Mediator.Cbi.PolPay.Pain002.Models.SubModels;

namespace Mediator.Cbi.PolPay.Pain002.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string MessageIdentification { get; set; }

        public string CreationDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string DbtrAgtBic { get; set; }

        public OriginalInfo OriginalInfo { get; set; }

        public OriginalPolPacs OriginalPolPacs { get; set; }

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

            if (OriginalInfo != null && string.IsNullOrWhiteSpace(OriginalInfo.OriginalCreateDateTime))
            {
                var errorCode = OriginalInfo.OriginalCreateDateTime is null
                ? RsCodeType.WrongInputParameters
                : RsCodeType.RequiredParameterIsNotEntered;

                errors.Add(new ErrorItem
                {
                    Code = (int)errorCode,
                    ParamName = nameof(OriginalInfo.OriginalCreateDateTime),
                    ParamPath = "OriginalInfo.OriginalCreateDateTime"
                });
            }

            //if (OriginalInfo != null && string.IsNullOrWhiteSpace(OriginalInfo.OriginalCreateDateTime))
            //    errors.Add(new ErrorItem() { Code = (int)RsCodeType.RequiredParameterIsNotEntered, ParamName = nameof(OriginalInfo.OriginalCreateDateTime), ParamPath = "OriginalInfo.OriginalCreateDateTime" });

            if (errors.Any())
                throw new MediatorException("DateTime Params Required", (int)RsCodeType.WrongInputParameters, errors);
        }
    }
}
