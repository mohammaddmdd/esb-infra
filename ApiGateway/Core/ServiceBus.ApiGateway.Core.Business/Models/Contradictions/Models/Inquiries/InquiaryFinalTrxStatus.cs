using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Models.Contradictions.Models.Inquiries
{
    public class InquiaryFinalTrxStatus
    {
        public const string ServiceUrl = "api/InquiaryFinalTrxStatus";

        public class Request
        {
            public string TransactionId { get; set; }
            /// <summary>
            /// به صورت شمسی ارسال گردد. (yyyy/MM/dd)
            /// </summary>
            public string FromDate { get; set; }
            /// <summary>
            /// به صورت شمسی ارسال گردد. (yyyy/MM/dd)
            /// </summary>
            public string ToDate { get; set; }
        }

        public class Response
        {
            public bool IsSuccess { get; set; }
            public string Message { get; set; }
            public int RsCode { get; set; }
            public ResultData ResultData { get; set; }
            public bool? IsNewPaya { get; set; }
        }

        public class ResultData
        {
            public string TransactionStatus { get; set; }
            public string ErrorMessege { get; set; }
            public string TransactionKind { get; set; }
            public string TransactionDate { get; set; }
            public string TransactionCode { get; set; }
            public Result Result { get; set; }
        }

        public class Result
        {
            public string IssuerMessage { get; set; }
            public SatnaResult SatnaResult { get; set; }
            public PayaResult PayaResult { get; set; }
            public int RsCode { get; set; }
            public string DocumentNumber { get; set; }

        }

        public class PayaResult
        {
            public string RefrenceNumber { get; set; }
            public string ExecutionDate { get; set; }
            public string TransactionDateTime { get; set; }
            public string Amount { get; set; }
            public string BankSwiftCode { get; set; }
            public string State { get; set; }
            public string BranchCode { get; set; }
            public string SourceIban { get; set; }
            public string SourceDepositNumber { get; set; }
            public string DestinationIban { get; set; }
            public string SourceComment { get; set; }
            public string AccountName { get; set; }
            public string NewFormatState { get; set; }
            public string DocumentNumber { get; set; }
            public string TransactionNumber { get; set; }
            public string DestinationBankCode { get; set; }
            public string DestinationBankName { get; set; }
        }

        public class SatnaResult
        {
            public string SourceReturnDepositNumber { get; set; }
            public string SourceCustomerNumber { get; set; }
            public string SourceName { get; set; }
            public string SourceLastName { get; set; }
            public string Amount { get; set; }
            public string RecieverName { get; set; }
            public string RecieverLastName { get; set; }
            public string DestinationBankName { get; set; }
            public string DestinationBranchName { get; set; }
            public string RecieverDepositNumber { get; set; }
            public string UserReferenceNumber { get; set; }
            public string ReferenceNumber { get; set; }
            public string CreationTime { get; set; }
            public string CreationDate { get; set; }
            public string UserName { get; set; }
            public string SendDate { get; set; }
            public string SendTime { get; set; }
            public string StatusCode { get; set; }
            public string StatusValue { get; set; }
            public string TransactionChannelType { get; set; }
            public string SourceIban { get; set; }
            public string DueDate { get; set; }
            public string DocumentNumber { get; set; }
            public string TransactionNumber { get; set; }
            public string DestinationBankCode { get; set; }
            public string DestinationBankSwiftCode { get; set; }
            public string SenderDepositNumber { get; set; }

        }

    }

    public class TransactionRequestBodySummary
    {
        public string NationalCode { get; set; }
        public bool? IsAutoVerify { get; set; }
    }


    public class IssuDocumentRequestBodyModel
    {
        public string TransferBillNumber { get; set; }
        public string CurrentBranch { get; set; }
        public long? SourceAmount { get; set; }
        public string SourceAccount { get; set; }
        public List<IssuDocumentRequestDocumentItem> DocumentItem { get; set; }
        public List<IssuDocumentRequestCreditors> Creditors { get; set; }

    }
    public class IssuDocumentRequestDocumentItem
    {
        public long Amount { get; set; }
        public string AccountNumber { get; set; }
        public string BranchCode { get; set; }
        public string DocumentItemType { get; set; }
        public string Comment { get; set; }
        public bool? IsDeptor { get; set; }
        public bool? IsDebtor { get; set; } 
        public string BillNumber { get; set; }

    }
    public class IssuDocumentRequestCreditors
    {
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public string DestinationAccount { get; set; }
        public long DestinationAmount { get; set; }
        public string DestinationComment { get; set; }
    }

    public class LoanSettlementRequestBodyModel
    {
        public string FileNumber { get; set; }

        public string GlEntity { get; set; }

        public string Type { get; set; }

        public string Amount { get; set; }

        public string EffectiveDate { get; set; }

        public string TransactionId { get; set; }

        public string Location { get; set; }
    }
}