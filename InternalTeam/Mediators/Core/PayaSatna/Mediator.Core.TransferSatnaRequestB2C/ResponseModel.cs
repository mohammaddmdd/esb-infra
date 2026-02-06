using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Core.TransferSatnaRequestB2C
{
    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.RegisterB2CMessageServiceVO")]
    public class RegisterB2CMessageServiceVO
    {
        [XmlElement(ElementName = "cost")]
        public string Cost { get; set; }
        [XmlElement(ElementName = "creationDate")]
        public string CreationDate { get; set; }
        [XmlElement(ElementName = "userReferenceNumber")]
        public string UserReferenceNumber { get; set; }
        [XmlElement(ElementName = "creationTime")]
        public string CreationTime { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "destinationBankCode")]
        public string DestinationBankCode { get; set; }
        [XmlElement(ElementName = "destinationBank")]
        public string DestinationBank { get; set; }
        [XmlElement(ElementName = "detail")]
        public string Detail { get; set; }
        [XmlElement(ElementName = "referenceNumber")]
        public string ReferenceNumber { get; set; }
        [XmlElement(ElementName = "sourceBankCode")]
        public string SourceBankCode { get; set; }
        [XmlElement(ElementName = "sourceBank")]
        public string SourceBank { get; set; }
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }
        [XmlElement(ElementName = "recieverPhoneNumber")]
        public string RecieverPhoneNumber { get; set; }
        [XmlElement(ElementName = "recieverPostalCode")]
        public string RecieverPostalCode { get; set; }
        [XmlElement(ElementName = "recieverNationalCode")]
        public string RecieverNationalCode { get; set; }
        [XmlElement(ElementName = "detailType")]
        public string DetailType { get; set; }
        [XmlElement(ElementName = "transactionChannel")]
        public string TransactionChannel { get; set; }
        [XmlElement(ElementName = "moneySourceAccount")]
        public string MoneySourceAccount { get; set; }
        [XmlElement(ElementName = "instructionId")]
        public string InstructionId { get; set; }
        [XmlElement(ElementName = "recieverFamilyNameOrCompanyName")]
        public string RecieverFamilyNameOrCompanyName { get; set; }
        [XmlElement(ElementName = "recieverNameOrCompanyType")]
        public string RecieverNameOrCompanyType { get; set; }
        [XmlElement(ElementName = "destinationIban")]
        public string DestinationIban { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "currencyVO")]
    public class CurrencyVO
    {
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "currencyISOCode")]
        public string CurrencyISOCode { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
    }

    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "otherValues")]
    public class OtherValues
    {
        [XmlElement(ElementName = "entry")]
        public Entry Entry { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
    public class TransferMoneyReturnVO
    {
        [XmlElement(ElementName = "currencyVO")]
        public CurrencyVO CurrencyVO { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public List<TransferMoneyReturnVO> TransferMoneyReturnVO { get; set; }
    }

    public class NewSatnaResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public NewSatnaResultData ResultData { get; set; }
    }

    public class NewSatnaResultData
    {
        public string Amount { get; set; }
        public string TransactionId { get; set; }
        public string CreationDate { get; set; }
        public string UserReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string CurrencyId { get; set; }
        public string Currency { get; set; }
        public string DestinationBankCode { get; set; }
        public string DestinationBank { get; set; }
        public string Description { get; set; }
        public string ReferenceNumber { get; set; }
        public string SourceBankCode { get; set; }
        public string SourceBank { get; set; }
        public string Status { get; set; }
        public string RecieverPhoneNumber { get; set; }
        public string RecieverPostalCode { get; set; }
        public string RecieverNationalCode { get; set; }
        public string DetailType { get; set; }
        public string TransactionChannel { get; set; }
        public string SourceAccount { get; set; }
        public string RecieverFamilyNameOrCompanyName { get; set; }
        public string RecieverNameOrCompanyType { get; set; }
        public string DestinationIban { get; set; }
        public string InstructionId { get; set; }
        public string TransactionCode { get; set; }
    }
}