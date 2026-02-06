using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.CurrencyRateInMarketService.Models
{
    //CCurrencyRateInMarketServiceResultVO


    [XmlRoot(ElementName = "com.fanap.business.shared.valueobjects.CurrencyRateTableVO")]
    public class CurrencyRateTableVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
    }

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
        public string _Reference { get; set; }
        [XmlElement(ElementName = "reference")]
        public string Reference { get; set; }
        [XmlElement(ElementName = "centralBankCode")]
        public string CentralBankCode { get; set; }
        [XmlElement(ElementName = "foreignName")]
        public string ForeignName { get; set; }
        [XmlElement(ElementName = "globalCode")]
        public string GlobalCode { get; set; }
        [XmlElement(ElementName = "marketRate")]
        public string MarketRate { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "exchangeRateChanges")]
        public ExchangeRateChanges ExchangeRateChanges { get; set; }
        [XmlElement(ElementName = "cashTypes")]
        public CashTypes CashTypes { get; set; }
        [XmlElement(ElementName = "swiftInfo")]
        public SwiftInfo SwiftInfo { get; set; }
        [XmlElement(ElementName = "referenceCurrency")]
        public ReferenceCurrency ReferenceCurrency { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
        [XmlElement(ElementName = "enable")]
        public string Enable { get; set; }
        [XmlElement(ElementName = "manualId")]
        public string ManualId { get; set; }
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
        public string _Reference { get; set; }
        [XmlElement(ElementName = "reference")]
        public string Reference { get; set; }
        [XmlElement(ElementName = "centralBankCode")]
        public string CentralBankCode { get; set; }
        [XmlElement(ElementName = "foreignName")]
        public string ForeignName { get; set; }
        [XmlElement(ElementName = "globalCode")]
        public string GlobalCode { get; set; }
        [XmlElement(ElementName = "marketRate")]
        public string MarketRate { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "exchangeRateChanges")]
        public ExchangeRateChanges ExchangeRateChanges { get; set; }
        [XmlElement(ElementName = "cashTypes")]
        public CashTypes CashTypes { get; set; }
        [XmlElement(ElementName = "swiftInfo")]
        public SwiftInfo SwiftInfo { get; set; }
        //[XmlElement(ElementName = "referenceCurrency")]
        //public ReferenceCurrency ReferenceCurrency { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
        [XmlElement(ElementName = "enable")]
        public string Enable { get; set; }
        [XmlElement(ElementName = "manualId")]
        public string ManualId { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ExchangeRateVO")]
    public class ExchangeRateVO
    {
        [XmlElement(ElementName = "sellRate")]
        public string SellRate { get; set; }
        [XmlElement(ElementName = "oneYearDeposit")]
        public string OneYearDeposit { get; set; }
        [XmlElement(ElementName = "callMoneyDeposit")]
        public string CallMoneyDeposit { get; set; }
        [XmlElement(ElementName = "oneDayDeposit")]
        public string OneDayDeposit { get; set; }
        [XmlElement(ElementName = "sixMonthDeposit")]
        public string SixMonthDeposit { get; set; }
        [XmlElement(ElementName = "nineMonthDeposit")]
        public string NineMonthDeposit { get; set; }
        [XmlElement(ElementName = "oneMonthDeposit")]
        public string OneMonthDeposit { get; set; }
        [XmlElement(ElementName = "threeMonthDeposit")]
        public string ThreeMonthDeposit { get; set; }
        [XmlElement(ElementName = "exchangeRate")]
        public string ExchangeRate { get; set; }
        [XmlElement(ElementName = "oneWeekDeposit")]
        public string OneWeekDeposit { get; set; }
        [XmlElement(ElementName = "buyRate")]
        public string BuyRate { get; set; }
        [XmlElement(ElementName = "currency")]
        public Currency Currency { get; set; }
    }

    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "long")]
        public string Long { get; set; }
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ExchangeRateVO")]
        public ExchangeRateVO ExchangeRateVO { get; set; }
        [XmlElement(ElementName = "com.fanap.business.shared.valueobjects.CurrencyRateTableVO")]
        public CurrencyRateTableVO CurrencyRateTableVO { get; set; }
        [XmlElement(ElementName = "map")]
        public Map Map { get; set; }
    }

    [XmlRoot(ElementName = "map")]
    public class Map
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
    }

    [XmlRoot(ElementName = "exchangeRateMapListVO")]
    public class ExchangeRateMapListVO
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.CurrencyRateInMarketServiceResultVO")]
    public class CurrencyRateInMarketServiceResultVO
    {
        [XmlElement(ElementName = "exchangeRateMapListVO")]
        public ExchangeRateMapListVO ExchangeRateMapListVO { get; set; }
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



}