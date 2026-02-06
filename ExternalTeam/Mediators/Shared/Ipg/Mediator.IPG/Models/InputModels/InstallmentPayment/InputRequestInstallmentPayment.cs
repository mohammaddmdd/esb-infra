using System.Linq;
using Newtonsoft.Json;
using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.IPG.Models.InputModels.InstallmentPayment
{
    public class InputRequestInstallmentPayment : BaseInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InstallationNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string Pin2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string Cvv2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string ExpireMonth { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string ExpireYear { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long ReferenceNumber { get; set; }

        public async Task Validate(UtilityManagments utilityManagments, string bankName, List<string> ignoreCheckCardValuesByBankName = null)
        {
            var errorList = new List<ErrorItem>();

            if (!await utilityManagments.CheckCardNumber(CardNumber))
                throw new MediatorException("CardNumberInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(CardNumber), CardNumber));

            if (ignoreCheckCardValuesByBankName == null || !ignoreCheckCardValuesByBankName.Any(a => a.Equals(bankName, System.StringComparison.OrdinalIgnoreCase)))
                await utilityManagments.CheckCardValues(CardNumber, Pin2, Cvv2, ExpireMonth.ToSafeInt(), ExpireYear.ToSafeInt(), 0, Terminal);

            var splitedTrxId = TransactionId.Split('-');
            if (splitedTrxId.Count() != 4)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.ErrorTransactionInvalid, nameof(TransactionId), TransactionId));

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList: errorList);
        }
    }
}