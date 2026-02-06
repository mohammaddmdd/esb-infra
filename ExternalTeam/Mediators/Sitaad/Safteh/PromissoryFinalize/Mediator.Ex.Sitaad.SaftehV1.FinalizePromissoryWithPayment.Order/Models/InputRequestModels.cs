using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Sitaad.SaftehV1.FinalizePromissoryWithPayment.Order.Shared;
using Mediator.Ex.Sitaad.SaftehV1.FinalizePromissoryWithPayment.Order.Helpers;

namespace Mediator.Ex.Sitaad.SaftehV1.FinalizePromissoryWithPayment.Order.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestId { get; set; }

        public string DataToBeDisplayed { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDepNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        public string DetailType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionDate { get; set; }

        public string SenderReturnDepositNumber { get; set; }

        public string SenderCustomerNumber { get; set; }

        public string DestBankCode { get; set; }

        public string CommissionDepositNumber { get; set; }

        public bool? IsFromBox { get; set; }

        public string SenderShahabCode { get; set; }

        public string SenderPostalCode { get; set; }

        public string SenderNationalCode { get; set; }

        public string SenderNameOrCompanyType { get; set; }

        public string SenderFamilyNameOrCompanyName { get; set; }

        public string SentToCentralBankIban { get; set; }

        public string UserId { get; set; }

        public string Currency { get; set; }

        public string SourceTMBillNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SignedPdf { get; set; }

        //---------------------------------------------------------------------

        public async Task Validate(IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            var errors = new List<ErrorItemWithValue>();

            (bool isSuccess, int rsCode) = await requestManager.CheckTransactionIdFormat(TransactionId, dispatcherMessage.Client);
            if (!isSuccess)
                errors.Add(new ErrorItemWithValue() { Code = (int)RsCodeType.TransactionIdIsNotCorrect, ParamName = nameof(TransactionId), ParamPath = nameof(TransactionId), Values = new List<object> { TransactionId } });

            if (errors.Any())
                throw new MediatorException("InputRequestInvalid", (int)RsCodeType.WrongInputParameters, errors);

            var isPod = CommonHelper.IsPodIban(dispatcherMessage, SourceDepNum);
            var rejectPodIban = CommonHelper.GetConfig(dispatcherMessage, "Ex-Safteh-RejectPodIban").ToSafeBool();
            if (rejectPodIban && isPod)
            {
                var startTime = CommonHelper.GetConfig(dispatcherMessage, "SatnaStartTime", "07:30:00");
                var endTime = CommonHelper.GetConfig(dispatcherMessage, "SatnaEndTime", "14:30:00");

                var satnaStartTime = DateTime.Today.Add(TimeSpan.Parse(startTime));
                var satnaEndTime = DateTime.Today.Add(TimeSpan.Parse(endTime));

                if (DateTime.Now < satnaStartTime || DateTime.Now > satnaEndTime)
                    throw new MediatorException("YourRequestIsOutOfDate", (int)RsCodeType.YourRequestIsOutOfDate, errors);
            }
        }
    }
}
