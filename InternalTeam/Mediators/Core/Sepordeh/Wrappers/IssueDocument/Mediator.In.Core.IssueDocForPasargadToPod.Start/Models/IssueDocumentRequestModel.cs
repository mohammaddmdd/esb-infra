using Mediator.In.Core.IssueDocForPasargadToPod.Start.Helper;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.DirectoryServices.Protocols;
using System.Linq;

namespace Mediator.In.Core.IssueDocForPasargadToPod.Start.Models
{
    public interface IRequestBody { }
    public class IssueDocumentRequestModel : IRequestBody
    {

        public IssueDocumentRequestModel()
        {
            DocumentItem = new List<DocumentItem>();
        }
        public string TransferType { get; set; }
        public TransactionKind TransactionKind { get; set; }
        public string SourceAccount { get; set; }
        public long? SourceAmount { get; set; }
        public string BranchCode { get; set; }
        public string CauseTypeCode { get;  set; }
        public string SourceComment { get; set; }
        public string DocumentItemType { get; set; }
        public string PersonnelCode { get; set; }
        public string DocumentItemTypeName { get; set; }
        public List<Creditor> Creditors { get; set; }
        public string TitleComment { get; set; }
        public string TransactionId { get; set; }
        public string BillId { get; set; }
        public string PayId { get; set; }
        public string CreditorCommand { get; set; }
        public string CreditorComment { get; set; }
        public string DebtorCommand { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string CurrentBranch { get; set; }
        public string Client { get; set; }
        public string TransferBillNumber { get; set; }
        public string DocumentTitle { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
        public string TerminalCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(POS,ATM,BATCH,TELLER,INTERNET,TELEPHONE,MOBILE,PINPAD,KIOSK,CARDPRESENTKIOSK)")]
        public string TransactionChannel { get; set; }
        public List<Detail> UserMetaData { get; set; }
        public bool? FromCMS { get; set; }
        public string DocumentTemplateCode { get; set; }
        public bool ShowDocumentNumber { get; set; }
        public bool DeactiveBillNumStarPrefix { get; set; }
        public string DocumentExtraInfoIgnoreSayahBizCheck { get; set; }
        public string TransactionType { get; set; }
        public string BusinessCode { get; set; }

        public bool Reversible { get; set; } = true;
        public string ApiKey { get; set; }
        public string Ip { get; set; }


        internal static IssueDocumentRequestModel Create(InputRequestModel mainInput, TransferTypeMapping type)
        {

            var incomignIssueReq = new IssueDocumentRequestModel();
            incomignIssueReq.DocumentTitle = mainInput.DocumentTitle;
            incomignIssueReq.TransactionId = mainInput.TransactionId;
            incomignIssueReq.TitleComment = mainInput.Comment;
            incomignIssueReq.ShowDocumentNumber = mainInput.ShowDocumentNumber;
            //incomignIssueReq.TransactionChannel = mainInput.TransactionChannel;
            incomignIssueReq.TransferBillNumber = mainInput.TransferBillNumber;
            incomignIssueReq.BranchCode = mainInput.BranchCode;
            incomignIssueReq.CauseTypeCode = DetailTypeMapping.MapToCoreDetails(mainInput.DetailType);
            incomignIssueReq.DocumentItem.Add(
                new DocumentItem()
                {
                    IsDebtor = true,
                    Amount = mainInput.Amount,
                    AccountNumber = mainInput.AccountNumber,
                    BranchCode = mainInput.BranchCode,
                    Comment = mainInput.Comment,
                    DocumentItemType = mainInput.TransferType.ToLowerInvariant() == "cashdeposittopod" ? "BOX" : "DEPOSIT",
                    SystemMetaData = mainInput.SourceMetaData,
                    PersonnelCode = mainInput.PersonnelCode,
                });

            if (!incomignIssueReq.DocumentItem.First().SystemMetaData.AnyNotNull())
            {
                incomignIssueReq.DocumentItem.First().SystemMetaData = new List<Detail>()
                {
                    new Detail (){Key = "TrxTerminalTypeCode" ,Value = mainInput.TransactionChannel }
                };
            }
            else
            {
                if (incomignIssueReq.DocumentItem.First().SystemMetaData.FirstOrDefault(s => s.Key == "TrxTerminalTypeCode") == null)
                {
                    incomignIssueReq.DocumentItem.First().SystemMetaData.Add(new Detail() { Key = "TrxTerminalTypeCode", Value = mainInput.TransactionChannel });
                }
                else
                {
                    incomignIssueReq.DocumentItem.First().SystemMetaData.FirstOrDefault(s => s.Key == "TrxTerminalTypeCode").Value = mainInput.TransactionChannel;
                }


            }

            incomignIssueReq.DocumentItem.Add(
                   new DocumentItem()
                   {
                       IsDebtor = false,
                       Amount = mainInput.Amount,
                       AccountNumber = type.CoreAccountNumber,
                       BranchCode = mainInput.BranchCode,
                       PersonnelCode = mainInput.PersonnelCode,
                       DocumentItemType = type.CoreAccountType.ToUpper(),
                       Comment = mainInput.Comment,
                       SystemMetaData = mainInput.DestinationMetaData,

                   });


            if (!incomignIssueReq.DocumentItem.Last().SystemMetaData.AnyNotNull())
            {
                incomignIssueReq.DocumentItem.Last().SystemMetaData = new List<Detail>()
                {
                    new Detail (){Key = "TrxTerminalTypeCode" ,Value = mainInput.TransactionChannel }
                };
            }
            else
            {
                if (incomignIssueReq.DocumentItem.Last().SystemMetaData.FirstOrDefault(s => s.Key == "TrxTerminalTypeCode") == null)
                {
                    incomignIssueReq.DocumentItem.Last().SystemMetaData.Add(new Detail() { Key = "TrxTerminalTypeCode", Value = mainInput.TransactionChannel });
                }
                else
                {
                    incomignIssueReq.DocumentItem.Last().SystemMetaData.FirstOrDefault(s => s.Key == "TrxTerminalTypeCode").Value = mainInput.TransactionChannel;
                }


            }

            return incomignIssueReq;
        }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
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
        public string PersonnelCode { get; set; }
    }

    public class DocumentItem
    {
        public DocumentItem()
        {
            SystemMetaData = new List<Detail>();
        }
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
    }

    public enum ItemTypes
    {
        DEPOSIT,
        ACCOUNT,
        TOPIC,
        VIRTUALBOX,
        BOX
    }
    public class TransferMoneyBillNumber
    {
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
    }
}
