using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Cbi.PolPay.ACMT023.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Cbi.PolPay.ACMT023.Shared;
using System.Collections.Generic;
using System.ComponentModel;
using Newtonsoft.Json;
using System.Linq;

namespace Mediator.Cbi.PolPay.ACMT023.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string MessageIdentification { get; set; }
           
        public string CreationDateTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string AssignerBankBIC { get; set; }
        
        public string AssignerBankName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string AssignerBranchId { get; set; }
        
        public string AssignerBranchName { get; set; }
                
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string AssigneeBankBIC { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string AssigneeBankName { get; set; }

        public Verification Verification { get; set; }

        public void Validate()
        {
            var errors = new List<ErrorItem>();

            if (string.IsNullOrEmpty(CreationDateTime))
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

            if (Verification != null && string.IsNullOrEmpty(Verification.PartyBirthDate))
            {
                var errorCode = Verification.PartyBirthDate is null
                ? RsCodeType.WrongInputParameters
                : RsCodeType.RequiredParameterIsNotEntered;

                errors.Add(new ErrorItem
                {
                    Code = (int)errorCode,
                    ParamName = nameof(Verification.PartyBirthDate),
                    ParamPath = "Verification.PartyBirthDate"
                });
            }

            if (errors.Any())
                throw new MediatorException("DateTime Params Required", (int)RsCodeType.WrongInputParameters, errors);
        }
    }
}
