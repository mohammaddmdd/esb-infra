using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Cms.BlockCardWithCardNumber.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [Description("شماره کارت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CardNumber { get; set; }

        public string Cause { get; set; }

        public string ClientType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FeePayType { get; set; }

        public string PayFeeAccountNumber { get; set; }

        public string DeviceIP { get; set; }

        public string TerminalId { get; set; }

        public string TerminalTypeCode { get; set; }
    }

    public enum CauseEnum
    {
        Normal = 1, //

        //ExceededPasswordRetryCount = 2,
        //ExpiredCard = 3,
        ClosedCard = 4, //
        //LostCard = 5, //
        StolenCard = 6, //
        //CreditAccountExpired = 7,
        SuspendCreditAccount = 8, //
        DamagedCard = 9, //
        //IssueCard = 10,
        //Deliver = 11,
        //ParentStateChanged = 12,
        //ClosedCreditAccount = 13,
        //NotActiveCardAccount = 14,
        Others = 15, //
        //EnabledCreditAccount = 16,
        //IssuingSecondaryCard = 17,
        //ExpiredUnactivatedDebitLoanCard = 18,
        //HotCardTransaction = 19,
        //CancelSellingGiftCard = 20,
        //FacilityAccountsExceeded = 21,
        //FacilityAccountIsSettled = 22,
        //Activation = 23,
        //MaknaCardSpecificationAnnounceRequestRejected = 24,
        //MaknaSecondaryCardRequestRejected = 25,
        //MaknaExtendCardRequestRejected = 26,
        //MaknaChangeCreditRequestRejected = 27,
        //MaknaCardSpecificationAnnounceRequestAccepted = 28,
        //MaknaExtendCardRequestAccepted = 29,
        //MaknaChangeCreditRequestAccepted = 30,
        ClosedDeposit = 31, //
        //LegalSentence = 32,
        //MaknaSecondaryCardRequestAccepted = 33,
        //MaknaExtendCardOrChangeCreditRequestRejected = 34,
        //MaknaExtendCardOrChangeCreditRequestAccepted = 35,
        //SecondaryCardRequest = 36,
        //CancelIssuingExchangeKioskBonCard = 37,
        //TemporarilyDisabled = 38,
        FraudDetection = 42 //
    }
}
