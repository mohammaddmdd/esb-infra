using Mediator.In.Core.TransferPodToPasargad.Order.Models.Helpers;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.TransferPodToPasargad.Order.Models
{
   
    public class IssueDocumentRequestModel 
    {
        public IssueDocumentRequestModel()
        {
            DocumentItem = new List<DocumentItem>(); 
        }
        public TransactionKind TransactionKind { get; set; }
        //[JsonProperty(Required = Required.Always)]
        public string SourceAccount { get; set; }
        //[JsonProperty(Required = Required.Always)]
        public long? SourceAmount { get; set; }
        public string BranchCode { get; set; }
        public string SourceComment { get; set; }
        public string DocumentItemType { get; set; }
        public string PersonnelCode { get; set; }
        public string DocumentItemTypeName { get; set; }
        public List<Creditor> Creditors { get; set; }
        public string TitleComment { get; set; }
        // public string BillSerialNumber { get; set; }
        public string TransactionId { get; set; }
        public string BillId { get; set; }
        public string PayId { get; set; }
        // public string JsonData { get; set; }
        // public IssueDocuemntResponse TransactionResponse { get; set; }
        public string CreditorCommand { get; set; }
        public string CreditorComment { get; set; }
        public string DebtorCommand { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string Client { get; set; }

        // FOR SPECIAL ISSUE DOCUMENT
        public string TransferBillNumber { get; set; }
        public string DocumentTitle { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
        public string TerminalCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(POS,ATM,BATCH,TELLER,INTERNET,TELEPHONE,MOBILE,PINPAD,KIOSK,CARDPRESENTKIOSK)")]
        public string TransactionChannel { get; set; }
        public List<Detail> UserMetaData { get; set; }
        public bool? FromCMS { get; set; }
        public string CauseTypeCode { get; set; }
        public string DocumentTemplateCode { get; set; }
        public bool ShowDocumentNumber { get; set; }
        public bool DeactiveBillNumStarPrefix { get; set; }
        public string DocumentExtraInfoIgnoreSayahBizCheck { get; set; }
        public string TransactionType { get; set; }
        public string BusinessCode { get; set; }
        //public List<DebtorDepositNumber> DebtorDepositNumber { get; set; }

        public bool Reversible { get; set; } = true;
        public string ApiKey { get; set; }
        public string Ip { get; set; }
        public List<Detail> SystemMetaData { get; set; }
        public string Confirmer { get; set; }

        public string IssueType { get; set; }
        public List<Detail> SrcItemUserMetaData { get; set; }

        internal static IssueDocumentRequestModel Create(InputRequestModel mainInput, TransferTypeMapping transitionalData, IssueDocumentConfig config, bool useConfigMetaData = true)
        {
            var incomignIssueReq = new IssueDocumentRequestModel();

            incomignIssueReq.TransactionId = mainInput.TransactionId;
            incomignIssueReq.ShowDocumentNumber = true;
            incomignIssueReq.Reversible = mainInput.Reversible;


            incomignIssueReq.DocumentTitle = mainInput.DocumentTitle;
            incomignIssueReq.TitleComment = mainInput.Comment;
            incomignIssueReq.IssueType = config.IssueType;
            incomignIssueReq.TransferBillNumber = mainInput.TransferBillNumber;
            incomignIssueReq.CauseTypeCode = DetailTypeMapping.MapToCoreDetails(mainInput.DetailType);
            //incomignIssueReq.TransactionChannel= mainInput.TransactionChannel;
            //بند بدهکار
            incomignIssueReq.DocumentItem.Add(
                new DocumentItem()
                {
                    IsDebtor = true,
                    Amount = mainInput.Amount,
                    AccountNumber = transitionalData.CoreTransitionalAccount,
                    BranchCode = mainInput.BranchCode,
                    Comment = mainInput.Comment,
                    DocumentItemType = transitionalData.TransitionalAccountType.ToUpper(),
                    PersonnelCode = mainInput.PersonnelCode,
                    BillNumber = mainInput.SrcBillNumber,
                    CustomerNumbers = mainInput.SrcCustomerNumbers,
                    SystemMetaData = CommonHelper.AddCoreDebtorMetaData(mainInput, useConfigMetaData),


                });

            // بند بستانکار
            incomignIssueReq.DocumentItem.Add(
               new DocumentItem()
               {
                   IsDebtor = false,
                   Amount = mainInput.Amount,
                   BranchCode = mainInput.BranchCode,
                   PersonnelCode = mainInput.PersonnelCode,
                   DocumentItemType = string.IsNullOrEmpty(transitionalData.CoreDestinationAccountType) ? mainInput.DesDocumentItemType.ToUpper() : transitionalData.CoreDestinationAccountType.ToUpper(),
                   Comment = mainInput.Comment,
                   SystemMetaData = CommonHelper.AddCoreCreditorMetaData( mainInput, transitionalData,useConfigMetaData)

               });

            return incomignIssueReq;
        }


        internal static IssueDocumentRequestModel CreateForPol(InputRequestModel mainInput, TransferTypeMapping transitionalData, IssueDocumentConfig config, bool useConfigMetaData = true)
        {
            var incomignIssueReq = new IssueDocumentRequestModel();

            incomignIssueReq.TransactionId = mainInput.TransactionId;
            incomignIssueReq.ShowDocumentNumber = true;
            incomignIssueReq.Reversible = mainInput.Reversible;

            incomignIssueReq.DocumentTitle = mainInput.DocumentTitle;
            incomignIssueReq.TitleComment = mainInput.Comment;
            incomignIssueReq.IssueType = config.IssueType;
            incomignIssueReq.TransferBillNumber = mainInput.TransferBillNumber;
            incomignIssueReq.CauseTypeCode = DetailTypeMapping.MapToCoreDetails(mainInput.DetailType);
            //incomignIssueReq.TransactionChannel= mainInput.TransactionChannel;
            //بند بدهکار
            incomignIssueReq.DocumentItem.Add(
                new DocumentItem()
                {
                    IsDebtor = true,
                    AccountNumber = transitionalData.CoreTransitionalAccount,
                    BranchCode = config.BranchCode,
                    Amount = mainInput.Amount,
                    Comment = mainInput.Comment,
                    DocumentItemType = mainInput.SrcDocumentItemType,
                    CustomerNumbers = mainInput.SrcCustomerNumbers,
                    SystemMetaData = CommonHelper.AddCoreDebtorMetaData(mainInput, useConfigMetaData),


                });

            // بند بستانکار
            incomignIssueReq.DocumentItem.Add(
               new DocumentItem()
               {
                   IsDebtor = false,
                   AccountNumber = mainInput.DesAccountNumber,
                   DocumentItemType = mainInput.DesDocumentItemType,
                   Amount = mainInput.Amount,
                   Comment = mainInput.Comment,
                   BillNumber = mainInput.DesBillNumber,
                   SystemMetaData = CommonHelper.AddCoreCreditorMetaData(mainInput, transitionalData, useConfigMetaData)

               });

            return incomignIssueReq;
        }
    }
    //public class IssueDocuemntResponse
    //{
    //    public string TransactionCode { get; set; }
    //    public List<TransactionAccountInfo> Detailts { get; set; }
    //}
    //public class DebtorDepositNumber
    //{
    //    public string DepositNumber { get; set; }
    //    public string Amount { get; set; }
    //}
    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }

    //public class TransactionAccountInfo
    //{
    //    public string DocumentNumber { get; set; }

    //}
    public class Creditor
    {
        //public (string docType, string faName, string accountNumber) DocumentType { get; set; }// = "DEPOSIT";
        public readonly string IsDebtor = "false";

        //[JsonProperty(Required = Required.Always)]
        public string DestinationAccount { get; set; }
        public long DestinationAmount { get; set; }
        public string DestinationComment { get; set; }
        public string DestinationSerialNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string DocumentItemTypeName { get; set; }
        public string BranchCode { get; set; }
        public string PersonnelCode { get; set; }
        public List<Detail> SystemMetaData { get; set; }
        public List<Detail> ItemUserMetaData { get; set; }
    }

    public class DocumentItem
    {
        public bool? IsDeptor { get; set; }
        public bool? IsDebtor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public decimal Amount { get; set; }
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
        public List<Detail> ItemUserMetaData { get; set; }
        public List<Detail> SystemMetaData { get; set; }
        public List<string> CustomerNumbers { get; set; }

        public string WithdrawalTool { get; set; }
        public string ItemBrokerage { get; set; }
    }

    public enum ItemTypes
    {
        DEPOSIT,
        ACCOUNT,
        TOPIC,
        VIRTUALBOX,
        BOX
    }

}
