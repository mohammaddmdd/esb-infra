using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculator.Models.SubModels;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculator.Models
{
    public class InputRequest
    {
        public string RequestId { get; set; }

        public string DataToBeDisplayed { get; set; }

        public long Amount { get; set; }

        public string SourceDepNum { get; set; }

        public string Description { get; set; }

        public string TransactionId { get; set; }

        public string DetailType { get; set; }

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

        public string ClientInfo { get; set; }

        public long? PaymentId { get; set; }        
    }


    public class BankSignInputRequest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public BankSignResultData ResultData { get; set; }
    }
}
