using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.TransferSatnaB2B.Models
{
    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.RegisterB2BMessageServiceVO")]
    public class RegisterB2BMessageServiceVO
    {
        [XmlElement(ElementName = "cost")]
        public string Cost { get; set; }
        [XmlElement(ElementName = "creationDate")]
        public string CreationDate { get; set; }
        [XmlElement(ElementName = "creationTime")]
        public string CreationTime { get; set; }
        [XmlElement(ElementName = "currencyId")]
        public string CurrencyId { get; set; }
        [XmlElement(ElementName = "destBankCode")]
        public string DestBankCode { get; set; }
        [XmlElement(ElementName = "detail")]
        public string Detail { get; set; }
        [XmlElement(ElementName = "moneySourceAccount")]
        public string MoneySourceAccount { get; set; }
        [XmlElement(ElementName = "referenceNumber")]
        public string ReferenceNumber { get; set; }
        [XmlElement(ElementName = "srcBankCode")]
        public string SrcBankCode { get; set; }
        [XmlElement(ElementName = "messageCode")]
        public string MessageCode { get; set; }
        [XmlElement(ElementName = "messageTitle")]
        public string MessageTitle { get; set; }
        [XmlElement(ElementName = "transactionNumber")]
        public string TransactionNumber { get; set; }
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }
        [XmlElement(ElementName = "codeDetail")]
        public string CodeDetail { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    public class NewSatnaResponseModel
    {
        public string Cost { get; set; }
        public string CreationDate { get; set; }
        public string CreationTime { get; set; }
        public string CurrencyId { get; set; }
        public string DestBankCode { get; set; }
        public string Detail { get; set; }
        public string MoneySourceAccount { get; set; }
        public string ReferenceNumber { get; set; }
        public string SrcBankCode { get; set; }
        public string MessageCode { get; set; }
        public string MessageTitle { get; set; }
        public string TransactionNumber { get; set; }
        public string Status { get; set; }
        public object RequestId { get; set; }
        public TransactionId TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionCode { get; set; }
        public object Id { get; set; }
        public DateTime InsertDate { get; set; }
    }

    public class RequestId
    {
        public string Value { get; set; }
    }

    public class TransactionId
    {
        public string Value { get; set; }
    }


}
