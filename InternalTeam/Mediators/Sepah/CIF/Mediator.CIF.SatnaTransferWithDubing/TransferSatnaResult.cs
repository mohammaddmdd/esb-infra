using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.CIF.SatnaTransferWithDubing
{
    [XmlRoot(ElementName = "owner")]
    public class Owner
    {
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "key")]
    public class Key
    {
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "exchangeRateChanges")]
    public class ExchangeRateChanges
    {
        [XmlElement(ElementName = "isTempSession")]
        public string IsTempSession { get; set; }
        [XmlElement(ElementName = "initialized")]
        public string Initialized { get; set; }
        [XmlElement(ElementName = "owner")]
        public Owner Owner { get; set; }
        [XmlElement(ElementName = "cachedSize")]
        public string CachedSize { get; set; }
        [XmlElement(ElementName = "role")]
        public string Role { get; set; }
        [XmlElement(ElementName = "key")]
        public Key Key { get; set; }
        [XmlElement(ElementName = "dirty")]
        public string Dirty { get; set; }
        [XmlElement(ElementName = "allowLoadOutsideTransaction")]
        public string AllowLoadOutsideTransaction { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "cashTypes")]
    public class CashTypes
    {
        [XmlElement(ElementName = "isTempSession")]
        public string IsTempSession { get; set; }
        [XmlElement(ElementName = "initialized")]
        public string Initialized { get; set; }
        [XmlElement(ElementName = "owner")]
        public Owner Owner { get; set; }
        [XmlElement(ElementName = "cachedSize")]
        public string CachedSize { get; set; }
        [XmlElement(ElementName = "role")]
        public string Role { get; set; }
        [XmlElement(ElementName = "key")]
        public Key Key { get; set; }
        [XmlElement(ElementName = "dirty")]
        public string Dirty { get; set; }
        [XmlElement(ElementName = "allowLoadOutsideTransaction")]
        public string AllowLoadOutsideTransaction { get; set; }
        [XmlAttribute(AttributeName = "class")]
        public string Class { get; set; }
    }

    [XmlRoot(ElementName = "currency")]
    public class Currency
    {
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }

    [XmlRoot(ElementName = "swiftInfo")]
    public class SwiftInfo
    {
        [XmlElement(ElementName = "isoCode")]
        public string IsoCode { get; set; }
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
        [XmlElement(ElementName = "currency")]
        public Currency Currency { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
    }

    [XmlRoot(ElementName = "referenceCurrency")]
    public class ReferenceCurrency
    {
        [XmlAttribute(AttributeName = "reference")]
        public string Reference { get; set; }
    }


    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.C2CReturnVO")]
    public class C2CReturnVO
    {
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
        [XmlElement(ElementName = "userReferenceNumber")]
        public string UserReferenceNumber { get; set; }
    }
}

