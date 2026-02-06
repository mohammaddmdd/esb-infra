using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mediator.IPG.Shareds;
using System.Linq;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestGetStatement :BaseInputRequest
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string Pin2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string Cvv2 { get; set; }        

        public ulong LoadCard { get; set; }        

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string ExpireMonth { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string ExpireYear { get; set; }

        public new long Amount { get; set; } = 0;

        public new string AppName { get; set; }

        public async Task Validate(UtilityManagments utilityManagments, string bankName, List<string> ignoreCheckCardValuesByBankName = null)
        {
            if (!await utilityManagments.CheckCardNumber(CardNumber))
                throw new MediatorException("CardNumberInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(CardNumber), CardNumber));

            if (ignoreCheckCardValuesByBankName == null || !ignoreCheckCardValuesByBankName.Any(a => a.Equals(bankName, System.StringComparison.OrdinalIgnoreCase)))
                await utilityManagments.CheckCardValues(CardNumber, Pin2, Cvv2, ExpireMonth.ToSafeInt(), ExpireYear.ToSafeInt(), LoadCard, Terminal);

        }
    }
}