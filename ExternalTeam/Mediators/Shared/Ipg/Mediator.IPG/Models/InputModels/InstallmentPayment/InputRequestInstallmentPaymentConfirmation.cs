using System.Linq;
using Newtonsoft.Json;
using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.IPG.Models.InputModels.InstallmentPayment
{
    public class InputRequestInstallmentPaymentConfirmation : BaseInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InstallationNumber { get; set; }

        public new string AppName { get; set; }

        public async void Validate(UtilityManagments utilityManagments)
        {
            var errorList = new List<ErrorItem>();

            if (!await utilityManagments.CheckCardNumber(CardNumber))
                throw new MediatorException("CardNumberInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(CardNumber), CardNumber));

            var res = TransactionId.Split('-');
            if (res.Count() != 4)
                errorList.Add(CommonHelpers.GetErrorItem((int)RsCodeType.ErrorTransactionInvalid, nameof(TransactionId), TransactionId));

            if (errorList != null && errorList.Any())
                throw new MediatorException("CheckInput", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}