using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.TransferSatnaRequest
{
    class TransferSatnaResponse
    {
    }
    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot("com.fanap.business.satna.valueobjects.C2CReturnVO", Namespace = "", IsNullable = false)]
    public class C2CReturnVO : GeneralVO
    {
        public string senderReturnDepositNumber { get; set; }
        public long senderCustomerNumber { get; set; }
        public string senderName { get; set; }
        public string senderLastName { get; set; }
        public string senderNationalCode { get; set; }
        public long cost { get; set; }
        public C2CReturnVOCurrency currency { get; set; }
        public string recieverName { get; set; }
        public string recieverLastName { get; set; }
        public string destBankName { get; set; }
        public object destBranchName { get; set; }
        public string recieverDepositNumber { get; set; }
        public ulong userReferenceNumber { get; set; }
        public string transactionChannelType { get; set; }
        public string description { get; set; }
        public string senderDepositNumber { get; set; }
        public string creationTime { get; set; }
        public string creationDate { get; set; }
    }

    /// <remarks/>
    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class C2CReturnVOCurrency
    {
        public long centralBankCode { get; set; }
        public string foreignName { get; set; }
        public long globalCode { get; set; }
        public bool marketRate { get; set; }
        public string name { get; set; }
        public bool reference { get; set; }
        public C2CReturnVOCurrencyExchangeRateChanges exchangeRateChanges { get; set; }
        public C2CReturnVOCurrencyCashTypes cashTypes { get; set; }
        public C2CReturnVOCurrencySwiftInfo swiftInfo { get; set; }
        public C2CReturnVOCurrencyReferenceCurrency referenceCurrency { get; set; }
        public long id { get; set; }
        public long version { get; set; }
        public long manualId { get; set; }
        public bool enable { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public partial class C2CReturnVOCurrencyExchangeRateChanges
    {
        public bool isTempSession { get; set; }
        public bool initialized { get; set; }
        public C2CReturnVOCurrencyExchangeRateChangesOwner owner { get; set; }
        public long cachedSize { get; set; }
        public string role { get; set; }
        public C2CReturnVOCurrencyExchangeRateChangesKey key { get; set; }
        public bool dirty { get; set; }
        public bool allowLoadOutsideTransaction { get; set; }     
    }

    /// <remarks/>
    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class C2CReturnVOCurrencyExchangeRateChangesOwner
    {
        [XmlAttribute()]
        public string reference { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class C2CReturnVOCurrencyExchangeRateChangesKey
    {        
        [XmlText()]
        public long Value { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class C2CReturnVOCurrencyCashTypes
    {
        public bool isTempSession { get; set; }
        public bool initialized { get; set; }
        public C2CReturnVOCurrencyCashTypesOwner owner { get; set; }
        public long cachedSize { get; set; }
        public string role { get; set; }
        public C2CReturnVOCurrencyCashTypesKey key { get; set; }
        public bool dirty { get; set; }
        public bool allowLoadOutsideTransaction { get; set; }       
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class C2CReturnVOCurrencyCashTypesOwner
    {
        [XmlAttributeAttribute()]
        public string @class { get; set; }
        [XmlAttributeAttribute()]
        public string reference { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class C2CReturnVOCurrencyCashTypesKey
    {        
        [XmlTextAttribute()]
        public long Value { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    public class C2CReturnVOCurrencySwiftInfo
    {

        public long isoCode { get; set; }
        public string swiftCode { get; set; }
        public C2CReturnVOCurrencySwiftInfoCurrency currency { get; set; }
        public ulong id { get; set; }
        public long version { get; set; }
    }

    [Serializable()]
    [DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true)]
    public class C2CReturnVOCurrencySwiftInfoCurrency
    {
        [XmlAttributeAttribute()]
        public string reference { get; set; }
    }

    [Serializable()]
    [DesignerCategory("code")]
    [XmlTypeAttribute(AnonymousType = true)]
    public class C2CReturnVOCurrencyReferenceCurrency
    {
        [XmlAttributeAttribute()]
        public string reference { get; set; }
    }

    public class EsbResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public string Amount {get; set;}
        public string RecieverName {get; set;}
        public string RecieverLastName {get; set;}
        public string DestinationDepNum {get; set;}
        public string UserReferenceNumber {get; set;}
        public string TransactionDate {get; set;}
        public string TransactionId {get; set;}
        public string TransactionCode {get; set;}
    }
    public class NewSatnaResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Amount { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RecieverName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RecieverLastName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DestinationDepNum { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UserReferenceNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionDate { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionCode { get; set; }
    }

}
