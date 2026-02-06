using System;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.CIF.IssueDocument
{
    public class IssueDocument
    {
        public TransactionKind TransactionKind { get; set; }
        public string SourceAccount { get; set; }
        public long SourceAmount { get; set; }
        public string BranchCode { get; set; }
        public string SourceComment { get; set; }
        public string DocumentItemType { get; set; }
        public string DocumentItemTypeName { get; set; }
        public List<Creditor> Creditors { get; set; }
        public string TitleComment { get; set; }
        public string BillSerialNumber { get; set; }
        public string TransactionId { get; set; }
        public string BillId { get; set; }
        public string PayId { get; set; }
        public string JsonData { get; set; }

        public IssueDocuemntResponse TransactionResponse { get; set; }

        public string CreditorCommand => string.Join("#", Creditors.Select(e => $"{e.DocumentItemType},{e.DestinationAccount},{e.IsDebtor},{e.DestinationAmount}"));
        public string CreditorComment => string.Join("#", Creditors.Select(e => $"{e.DestinationComment}"));
        public string DebtorCommand => $@"{DocumentItemType},{SourceAccount},true,{SourceAmount}";

        public string GetExtraInfoCommand(string transferBillNumber)
        {
            var result = string.Join("#", Creditors.Select(e => $"{transferBillNumber}"));
            return result;
        }

        public void FillDocumentType()
        {
            DocumentItemType = string.IsNullOrWhiteSpace(DocumentItemType) ? SourceAccount.GetDocumentType().docType : DocumentItemType.ToUpper();
            SourceAccount = !SourceAccount.Contains("@") && DocumentItemType == "TOPIC" ? SourceAccount + "@" + BranchCode : SourceAccount;
            DocumentItemTypeName = DocumentItemType.GetDocumentName();
            Creditors.ForEach(e => e.DocumentItemType = string.IsNullOrWhiteSpace(e.DocumentItemType) ? e.DestinationAccount.GetDocumentType().docType : e.DocumentItemType.ToUpper());
            Creditors.ForEach(e => e.DocumentItemTypeName = e.DocumentItemType.GetDocumentName());
            Creditors.ForEach(e => e.DestinationAccount = !e.DestinationAccount.Contains("@") && e.DocumentItemType == "TOPIC" ? e.DestinationAccount + "@" + e.BranchCode : e.DestinationAccount);
        }
        public void CreateCommentWithTransKind()
        {
            switch (TransactionKind)
            {
                case TransactionKind.TransferAccountToCard:
                    TitleComment = "انتقال وجه از حساب سپه به حساب کارت پیش فرض";
                    SourceComment = $@"برداشت وجه از {DocumentItemTypeName} به شماره {SourceAccount} به  مبلغ {SourceAmount:N0} جهت انتقال وجه ";
                    Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {DocumentItemTypeName} به شماره {SourceAccount} به مبلغ {SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} به شماره {e.DestinationAccount} به مبلغ {e.DestinationAmount:N0}ريال جهت انتقال وجه ");
                    break;
                default:
                    TitleComment = "انتقال وجه";
                    SourceComment = $@"انتقال وجه از {DocumentItemTypeName} {SourceAccount} به مبلغ  {SourceAmount:N0}ريال";
                    Creditors.ForEach(e => e.DestinationComment = $@"انتقال وجه از {DocumentItemTypeName} {SourceAccount} به {e.DocumentItemTypeName} {e.DestinationAccount} به مبلغ {e.DestinationAmount:N0}ريال");
                    break;
            }
        }

        public class IssueDocuemntResponse
        {
            public string TransactionCode { get; set; }
            public List<TransactionAccountInfo> Detailts { get; set; }
        }

        public class TransactionAccountInfo
        {
            public string DocumentNumber { get; set; }

        }
        public class Creditor
        {
            public readonly string IsDebtor = "false";
            public string DestinationAccount { get; set; }
            public long DestinationAmount { get; set; }
            public string DestinationComment { get; set; }
            public string DestinationSerialNumber { get; set; }
            public string DocumentItemType { get; set; }
            public string DocumentItemTypeName { get; set; }
            public string BranchCode { get; set; }
            public string DestinationCardNumber { get; set; }
        }
    }
}
