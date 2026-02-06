using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Ex.In.Core.CashingCheque.IssueDoc.Order.Models.SubModels;

public class IssueDocument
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

    public List<IssueDocDetail> UserMetaData { get; set; }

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

    public List<IssueDocDetail> SystemMetaData { get; set; }
}
