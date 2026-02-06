using Mediator.Ex.Sayah.CustomerHasCommonShebaId.Shared;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Sayah.CustomerHasCommonShebaId.Models
{
    public class InputRequest
    {
        [Description("نوع متقاضی")]
        [JsonProperty(Required = Required.Always)]
        public long AccountOwnerType { get; set; }

        [Description("شماره ملی شخص حقیقی")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string NationalId { get; set; }

        [Description("شناسه حقوقی اشخاص حقوقی یا کد فیدای اتباع خارجی")]
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194")]
        public string LegalId { get; set; }

        [Description("شماره شبای حساب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShebaId { get; set; }

        internal void Validate()
        {
            var errors = new List<ErrorItem>();

            if (string.IsNullOrWhiteSpace(NationalId) && string.IsNullOrWhiteSpace(LegalId))
            {
                errors.Add(new ErrorItemWithValue { Code = (int)RsCodeType.OnePrarameterIsMandatory, ParamName = nameof(NationalId), ParamPath = nameof(NationalId) });

                errors.Add(new ErrorItemWithValue { Code = (int)RsCodeType.OnePrarameterIsMandatory, ParamName = nameof(LegalId), ParamPath = nameof(LegalId) });
            }
            if (!string.IsNullOrWhiteSpace(NationalId) && !string.IsNullOrWhiteSpace(LegalId))
            {
                errors.Add(new ErrorItemWithValue { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(NationalId), ParamPath = nameof(NationalId) });

                errors.Add(new ErrorItemWithValue { Code = (int)RsCodeType.EnterAtLeastOneOfTheParameters, ParamName = nameof(LegalId), ParamPath = nameof(LegalId) });
            }

            if (errors.Any())
                throw new MediatorException("InvalidRequest", (int)RsCodeType.WrongInputParameters, errors);
        }
    }
}
