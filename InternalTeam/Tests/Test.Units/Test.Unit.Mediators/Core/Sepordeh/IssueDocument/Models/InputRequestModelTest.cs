using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;

namespace Test.Unit.Mediators.Core.Sepordeh.IssueDocument.Models
{
    public class InputRequestModelTest
    {
        public TransactionKind TransactionKind { get; set; }
        public string SourceAccount { get; set; }
        public long? SourceAmount { get; set; }
        public string BranchCode { get; set; }
        public string SourceComment { get; set; }
        public string DocumentItemType { get; set; }
        public string PersonnelCode { get; set; }
        public string DocumentItemTypeName { get; set; }
        public List<Creditor> Creditors { get; set; }
        public string TitleComment { get; set; }
        public string BillSerialNumber { get; set; }
        public string TransactionId { get; set; }
        public string BillId { get; set; }
        public string PayId { get; set; }
        public string JsonData { get; set; }
        public IssueDocuemntResponse TransactionResponse { get; set; }
        public string CreditorCommand { get; set; }
        public string CreditorComment { get; set; }
        public string DebtorCommand { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string Client { get; set; }

        public string GetExtraInfoCommand(string transferBillNumber)
        {
            var result = string.Join("#", Creditors.Select(e => $"{transferBillNumber}"));
            return result;
        }

        public void FillDocumentType()
        {
            DocumentItemType = string.IsNullOrWhiteSpace(DocumentItemType) ?
                               SourceAccount.GetDocumentType().docType :
                               DocumentItemType.ToUpper();

            SourceAccount = !string.IsNullOrEmpty(SourceAccount) && !SourceAccount.Contains("@") && DocumentItemType == "TOPIC" ?
                            SourceAccount + "@" + BranchCode :
                              (DocumentItemType == "VIRTUALBOX") ?
                              BranchCode + "@" + PersonnelCode :
                              SourceAccount;

            DocumentItemTypeName = DocumentItemType.GetDocumentName();

            Creditors.ForEach(e => e.DocumentItemType = string.IsNullOrWhiteSpace(e.DocumentItemType) ?
                                   e.DestinationAccount.GetDocumentType().docType :
                                   e.DocumentItemType.ToUpper());

            Creditors.ForEach(e => e.DocumentItemTypeName = e.DocumentItemType.GetDocumentName());

            Creditors.ForEach(e => e.DestinationAccount = !string.IsNullOrEmpty(e.DestinationAccount) && !e.DestinationAccount.Contains("@") && e.DocumentItemType == "TOPIC" ?
                                   e.DestinationAccount + "@" + e.BranchCode :
                                   e.DocumentItemType == "VIRTUALBOX" ?
                                   e.BranchCode + "@" + e.PersonnelCode :
                                   e.DestinationAccount);
        }

        public void CreateCommentWithTransKind(string inpuData)
        {
            var sourceAccount = string.IsNullOrEmpty(SourceAccount) && DocumentItemType == "VIRTUALBOX" ? PersonnelCode : SourceAccount;

            switch (TransactionKind)
            {
                case TransactionKind.BillPayment:
                    TitleComment = "پرداخت قیض ";
                    SourceComment = $@"برداشت وجه از {DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {SourceAmount:N0} ريال جهت پرداخت قبض";
                    Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {DocumentItemTypeName} {sourceAccount} به مبلغ {SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount) } به مبلغ {e.DestinationAmount:N0}ريال جهت پرداخت قبض");
                    break;
                case TransactionKind.ChargeCard:
                    TitleComment = "خرید شارژ";
                    SourceComment = $@"برداشت وجه از {DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {SourceAmount:N0} ريال جهت خرید شارژ";
                    Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {DocumentItemTypeName} {sourceAccount} به مبلغ {SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount) } به مبلغ {e.DestinationAmount:N0}ريال جهت خرید شارژ");
                    break;
                case TransactionKind.EPayment:
                    TitleComment = "تراکنش خرید";
                    SourceComment = $@"برداشت وجه از {DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {SourceAmount} جهت تراکنش خرید";
                    Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {DocumentItemTypeName} {sourceAccount} به مبلغ {SourceAmount:N0}ريال و واریز مبلغ {e.DestinationAmount:N0}ريال به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount) } جهت تراکنش خرید");
                    break;
                case TransactionKind.Refund:
                    break;
                case TransactionKind.PayOrder:
                    TitleComment = "انتقال وجه";
                    SourceComment = $@"برداشت وجه از {DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {SourceAmount:N0}ريال جهت انتقال وجه ";
                    Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {DocumentItemTypeName} به شماره {sourceAccount} به مبلغ {SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} به شماره {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount) } به مبلغ {e.DestinationAmount:N0}ريال جهت انتقال وجه ");
                    break;
                case TransactionKind.CardInformation:
                    break;
                case TransactionKind.GetStatement:
                    break;
                case TransactionKind.ChangePin:
                    break;
                case TransactionKind.MciTopup:
                    break;
                case TransactionKind.AccountInformation:
                    break;
                case TransactionKind.TransferToAccount:
                    break;
                case TransactionKind.OnlineBillPayment:
                    break;
                case TransactionKind.PrepareOnlineBill:
                    break;
                case TransactionKind.OnlineBillTracking:
                    break;
                case TransactionKind.ThirdPartyPayment:
                    break;
                case TransactionKind.GetSubAccount:
                    break;
                case TransactionKind.CardAuthenticate:
                    break;
                case TransactionKind.ComprehensiveBillPayment:
                    TitleComment = "پرداخت قیض";
                    SourceComment = $@"برداشت وجه از {DocumentItemTypeName} {sourceAccount} به مبلغ {SourceAmount:N0} ريال جهت پرداخت قبض." + $" شناسه قبض: {BillId}, شناسه پرداخت: {PayId}.";
                    Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {DocumentItemTypeName} {sourceAccount} و واریز وجه به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount) } به مبلغ {e.DestinationAmount:N0} ريال جهت پرداخت قبض." + $" شناسه قبض: {BillId}, شناسه پرداخت: {PayId}.");
                    break;
                case TransactionKind.ComprehensiveChargePayment:
                    TitleComment = "خرید شارژ";
                    SourceComment = $@"برداشت وجه از {DocumentItemTypeName} {sourceAccount} به مبلغ {SourceAmount:N0} ريال جهت خرید شارژ.";
                    Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {DocumentItemTypeName} {sourceAccount} به مبلغ {SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0} ريال جهت خرید شارژ");
                    break;
                case TransactionKind.InstallmentPaymentByContractNumber:
                case TransactionKind.KowsarInstallmentPayment:
                    var installmentMoreDetail = inpuData.JsonDeserialize<InstallmentDetail>();
                    TitleComment = "سند برداشت قسط از حساب اقساط - اعتبارات ";
                    SourceComment = $@"برداشت قسط به شماره قرارداد  {installmentMoreDetail.MoreDetail.ContractNumber}از {DocumentItemTypeName} مشتری به شماره {this.SourceAccount} به مبلغ {this.SourceAmount}ريال";
                    Creditors.ForEach(e => e.DestinationComment = $@"برداشت قسط به شماره قرارداد  {installmentMoreDetail.MoreDetail.ContractNumber}از {DocumentItemTypeName} مشتری به شماره {DocumentItemTypeName} {SourceAccount} به مبلغ {SourceAmount:N0} ریال و واریز مبلغ {e.DestinationAmount:N0}ريال به {e.DocumentItemTypeName} {e.DestinationAccount}.");
                    break;
                case TransactionKind.ArdPayment:
                    break;
                case TransactionKind.IssueDocument:
                    break;
                case TransactionKind.Assurance:
                    TitleComment = "پرداخت حق بیمه";
                    SourceComment = $@"برداشت وجه از {DocumentItemTypeName} {sourceAccount} به مبلغ {SourceAmount:N0} ريال جهت پرداخت حق بیمه." + (!string.IsNullOrWhiteSpace(SourceComment) ? " - " + SourceComment : "");
                    Creditors.ForEach(e => e.DestinationComment = $@"برداشت وجه از {DocumentItemTypeName} {sourceAccount} به مبلغ {SourceAmount:N0}ريال و واریز به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0} ريال جهت پرداخت حق بیمه" + (!string.IsNullOrWhiteSpace(e.DestinationComment) ? " - " + e.DestinationComment : ""));
                    break;
                default:
                    TitleComment = "انتقال وجه";
                    SourceComment = $@"انتقال وجه از {DocumentItemTypeName} {sourceAccount} به مبلغ  {SourceAmount:N0}ريال" + (!string.IsNullOrWhiteSpace(SourceComment) ? " - " + SourceComment : "");
                    Creditors.ForEach(e => e.DestinationComment = $@"انتقال وجه از {DocumentItemTypeName} {sourceAccount} به {e.DocumentItemTypeName} {(string.IsNullOrEmpty(e.DestinationAccount) ? e.PersonnelCode : e.DestinationAccount)} به مبلغ {e.DestinationAmount:N0}ريال" + (!string.IsNullOrWhiteSpace(e.DestinationComment) ? " - " + e.DestinationComment : ""));
                    break;
            }
        }

        // FOR SPECIAL ISSUE DOCUMENT
        public string TransferBillNumber { get; set; }
        public string DocumentTitle { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
        public string TerminalCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(POS,ATM,BATCH,TELLER,INTERNET,TELEPHONE,MOBILE,PINPAD,KIOSK,CARDPRESENTKIOSK)")]
        public string TransactionChannel { get; set; }

        public string DocumentExtraInfo
        {
            get
            {
                var terminalCode = string.IsNullOrEmpty(TerminalCode) ? "" : $"terminalCode={TerminalCode}";
                var transactionChannel = string.IsNullOrEmpty(TransactionChannel) ? "" : $"transactionChannel={TransactionChannel}";

                return string.Join("$", terminalCode, transactionChannel).TrimStart('$');
            }
        }

        public bool ShowDocumentNumber { get; set; }
    }

    public class Creditor
    {
        public readonly string IsDebtor = "false";
        public string DestinationAccount { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long DestinationAmount { get; set; }
        public string DestinationComment { get; set; }
        public string DestinationSerialNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string DocumentItemTypeName { get; set; }
        public string BranchCode { get; set; }
        public string PersonnelCode { get; set; }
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

    public class DocumentItem
    {
        public bool IsDeptor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public long Amount { get; set; }
        public string Comment { get; set; }
        public string PersonnelCode { get; set; }
        public string BillNumber { get; set; }
        public string ItemSOC { get; set; }
        public string IsoCode { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public string TransactionFirstName { get; set; }
        public string TransactionLastName { get; set; }
        public string SrcDepositNumber { get; set; }
        public string DestDepositNumber { get; set; }
        public string SideName { get; set; }
        public string SequenceCounter { get; set; }
        public string RRN { get; set; }
        public string AcquireBankId { get; set; }
        public string AcquireBankCode { get; set; }
        public string AcquireBankName { get; set; }
        public string GateType { get; set; }
    }

    public class InstallmentDetail : InputRequestModelTest
    {
        public InstallmentPaymentDetail MoreDetail { get; set; }
    }

    public class InstallmentPaymentDetail
    {
        public InstallmentPaymentDetail()
        {
        }

        public string ContractNumber { get; set; }
    }
}
