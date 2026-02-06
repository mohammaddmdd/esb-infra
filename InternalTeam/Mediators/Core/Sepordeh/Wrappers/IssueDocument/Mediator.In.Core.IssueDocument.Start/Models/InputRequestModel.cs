using System.Collections.Generic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.IssueDocument.Start.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        public string SourceAccount { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
        public bool? IsPod { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string TransactionId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<Creditor> Creditors { get; set; }
        public long? SourceAmount { get; set; }
        public List<Detail> SystemMetaData { get; set; }
        public bool DeactiveBillNumStarPrefix { get; set; }
        public string TransferBillNumber { get; set; }
        public string GuildCode { get; set; }
        public string Wallet { get; set; }
        public string CauseTypeCode { get; set; }

}
    public class Creditor
    {
        public string DestinationAccount { get; set; }
        public string DestinationAmount { get; set; }
        public string DestinationComment { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }


    public class DocumentItem
    {
        public bool? IsDeptor { get; set; }
        public bool? IsDebtor { get; set; }
        public string AccountNumber { get; set; }
        public long Amount { get; set; }
        public string IsoCode { get; set; }
        public string TransactionFirstName { get; set; }
        public string TransactionLastName { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }

}

