using System;
using IPG.Gateway;
using System.Linq;
using Newtonsoft.Json;
using Fanap.IPG.Common;
using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using System.Threading.Tasks;
using System.Collections.Generic;
using Fanap.IPG.Common.Exceptions;
using Fanap.IPG.Common.IPGApplication;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestBillPayment : BaseInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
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

        public string Track2 { get; set; }

        public string PinBlock { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string BillIdentification { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PaymentIdentification { get; set; }      

        public long? BatchNumber { get; set; }

        public bool IsUndefinedBill { get; set; }

        public ulong LoadCard { get; set; }

        public UiLanguages Language { get; set; }

        public new string AppName { get; set; }

        public new decimal? Amount { get; set; }


        public async Task Validate(DispatcherMessage dispatcherMessage, UtilityManagments utilityManagments, string bankName, List<string> ignoreCheckCardValuesByBankName = null, int billIdMaxLength = 0, int payIdMaxLength = 0, string billPaymentAccessList = null)
        {
            if (!string.IsNullOrWhiteSpace(BillIdentification) && BillIdentification.Length > billIdMaxLength)
                throw new LocalException("BillIdentificationMoreThan13Digits", Messages.IncorrectBillPayId);

            if (!string.IsNullOrWhiteSpace(PaymentIdentification) && PaymentIdentification.Length > payIdMaxLength)
                throw new LocalException("PaymentIdentificationMoreThan13Digits", Messages.IncorrectBillPayId);

            if (!string.IsNullOrWhiteSpace(Track2) && !string.IsNullOrWhiteSpace(PinBlock))
            {
                if (!Utility.CheckTranck2(Track2))
                    throw new LocalException("InvalidTrack2", Messages.NotApproval);
                CardNumber = Track2.SplitString("=")[0];
            }
            else
            {
                if (!await utilityManagments.CheckCardNumber(CardNumber))
                    throw new MediatorException("CardNumberInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(CardNumber), CardNumber));


                if (ignoreCheckCardValuesByBankName == null || !ignoreCheckCardValuesByBankName.Any(a => a.Equals(bankName, StringComparison.OrdinalIgnoreCase)))
                    await utilityManagments.CheckCardValues(CardNumber, Pin2, Cvv2, ExpireMonth.ToSafeInt(), ExpireYear.ToSafeInt(), LoadCard, Terminal);
            }

            if (CardNumber.IsShetabCard(dispatcherMessage))
            {
                var validList = !string.IsNullOrWhiteSpace(billPaymentAccessList) ? billPaymentAccessList.SplitString(",") : null;

                if (validList != null && validList.Any() && !validList.Contains(Terminal.ToString()))
                    throw new LocalException("BillPaymentDoesNotAllowedOnThisCard", Messages.ServiceNotAllowedOnCard, MessageResult.ServiceNotAllowedOnCard, nameof(CardNumber), CardNumber.ToCardNumDisplayFormat());
            }

            var errorList = new List<ErrorItem>();

            if (TransactionId.SplitString("-").Length != 4)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.ErrorTransactionInvalid, nameof(TransactionId), TransactionId));

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList: errorList);
        }
    }
}
