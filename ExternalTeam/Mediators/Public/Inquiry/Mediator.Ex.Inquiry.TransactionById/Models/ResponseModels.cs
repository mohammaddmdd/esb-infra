using System;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Inquiry.TransactionById.Models
{
    //public class Response
    //{
    //    public List<object> Transactions { get; set; }
    //}

    public class OriginalTransResponse
    {        
        public string TransactionId { get; set; }
        public int State { get; set; }
        public DateTime RequestDateTime { get; set; }
        [JsonProperty(Required = Required.Always)]
        public string ResponseBody { get; set; }
    }
    
    public class TransactionKindResponse
    {
        public string TransactionKindStep { get; set; }
    }

    public class SayahFollowCodeResponse
    {
        public string FollowCode { get; set; }
    }

    public class BillPaymentResponse
    {
        public string Cardnumber { get; set; }
        public bool IsSuccess { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
        public string BillIdentification { get; set; }
        public string PaymentIdentification { get; set; }
        public string Terminal { get; set; }
        public string TransactionType { get; set; }
    }

    public class ThirdPartyPaymentResponse
    {
        public string Cardnumber { get; set; }
        public bool IsSuccess { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
        public long? Amount { get; set; }
        public string CompanyName { get; set; }
        public string Terminal { get; set; }
        public string TransactionType { get; set; }
    }

    public class ChargeTopupPaymentResponse
    {
        public string Cardnumber { get; set; }
        public bool IsSuccess { get; set; }
        public string SeqNumber { get; set; }
        public string ReferenceNumber { get; set; }
        public DateTime? TransDate { get; set; }
        public string UnqReferenceNumber { get; set; }
        public long? ChargeCompany { get; set; }
        public string Terminal { get; set; }
        public long? CardAmount { get; set; }
        public string Mobile { get; set; }
        public string TransactionType { get; set; }
    }

    public class FinalizePromissoryResponse
    {
        public long? Status { get; set; }
        public string PromissoryId { get; set; }
        public string MultiSignedPdf { get; set; }
        public string TransactionId { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string UserReferenceNumber { get; set; }
        public string TransactionCode { get; set; }        
    }

    public class ChargingResponse
    {        
        public bool IsSuccess { get; set; }
        public string ReceivedDt { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string TerminalId { get; set; }
        public string Guid { get; set; }
        public string SerialNum { get; set; }
        public string Pin { get; set; }        
    }

    public class BillChargeResponse
    {
        public bool IsSuccess { get; set; }
        public string ReceivedDt { get; set; }
        public string TraceNo { get; set; }
        public string ReferenceNo { get; set; }
        public string TerminalId { get; set; }
        public string Guid { get; set; }
        public string BillId { get; set; }
        public string PaymentId { get; set; }
        public string PAN { get; set; }
        public string OrganizationType { get; set; }
        public string TerminalType { get; set; }
        public string Period { get; set; }
        public string FileNumber { get; set; }
        public string BillChargeAmount { get; set; }        
    }
}