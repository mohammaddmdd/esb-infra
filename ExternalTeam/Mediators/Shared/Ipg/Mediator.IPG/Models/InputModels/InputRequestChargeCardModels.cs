using System;
using IPG.Gateway;
using System.Linq;
using Newtonsoft.Json;
using Fanap.IPG.Common;
using IPG.CommonLibrary;
using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using System.Collections.Generic;
using Fanap.IPG.Common.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestChargeCard : BaseInputRequest
    {
        public new string TransactionId { get; set; }

        public long VoucherType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }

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

        public ulong LoadCard { get; set; }

        public int Count { get; set; }

        public new string AppName { get; set; }

        public UiLanguages Language { get; set; }

        public async Task Validate(UtilityManagments utilityManagments, string bankName, List<string> ignoreCheckCardValuesByBankName = null)
        {
            if (!await utilityManagments.CheckCardNumber(CardNumber))
                throw new MediatorException("CardNumberInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(CardNumber), CardNumber));

            if (ignoreCheckCardValuesByBankName == null || !ignoreCheckCardValuesByBankName.Any(a => a.Equals(bankName, StringComparison.OrdinalIgnoreCase)))
                await utilityManagments.CheckCardValues(CardNumber, Pin2, Cvv2, ExpireMonth.ToSafeInt(), ExpireYear.ToSafeInt(), LoadCard, Terminal);

            try
            {
                var amount = Utility.ConvertToEnum<ChargeCardAmount>(Amount);
            }
            catch
            {
                throw new LocalException("Charge amount does not exist in valid list", MessageText.GetMessageText(MessageText.INVALID_CYBERCARD_AMOUNT_CODE, Language), MessageResult.InvalidAmount, "Amount", Amount.ToString());
            }
        }
    }
}
