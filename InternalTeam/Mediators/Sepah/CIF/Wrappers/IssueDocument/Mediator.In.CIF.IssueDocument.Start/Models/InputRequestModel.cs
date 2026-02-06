﻿using ServiceBus.ApiGateway.Core.Business.Enums;


namespace Mediator.In.CIF.IssueDocument.Start.Models
{
    public class InputRequestModel
    {
        public string DestinationCard {  get; set; }
        public string Amount{ get; set; }
        public TransactionKind TransactionKind { get; set; }
        public string SourceAccount { get; set; }
        public long SourceAmount { get; set; }
        public string BranchCode { get; set; }
        public string SourceComment { get; set; }
        public string TransactionId { get; set; }
        public string DocumentItemType { get; set; }
        public string DocumentItemTypeName { get; set; }
        public string BillSerialNumber { get; set; }
        public class Creditor
        {
            public readonly string IsDebtor = "false";
            public string DestinationAccount { get; set; }
            public long DestinationAmount { get; set; }
            public string DestinationComment { get; set; }
            public string DestinationCardNumber { get; set; }
        }

        public List<Detail> SystemMetaData { get; set; }

        public List<DocumentItem> DocumentItem { get; set; }

        public string DocumentTitle { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    public class DocumentItem
    {
        public bool? IsDebtor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        public List<Detail> SystemMetaData { get; set; }   
    }
}