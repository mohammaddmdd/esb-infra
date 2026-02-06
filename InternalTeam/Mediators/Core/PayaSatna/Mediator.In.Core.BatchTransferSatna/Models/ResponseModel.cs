using System.Xml.Serialization;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.BatchTransferSatna.Models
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
        [XmlElement(ElementName = "manualId")]
        public string ManualId { get; set; }
        [XmlElement(ElementName = "enable")]
        public string Enable { get; set; }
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
        [XmlElement(ElementName = "senderReturnDepositNumber")]
        public string SenderReturnDepositNumber { get; set; }
        [XmlElement(ElementName = "senderCustomerNumber")]
        public string SenderCustomerNumber { get; set; }
        [XmlElement(ElementName = "senderName")]
        public string SenderName { get; set; }
        [XmlElement(ElementName = "senderLastName")]
        public string SenderLastName { get; set; }
        [XmlElement(ElementName = "senderNationalCode")]
        public string SenderNationalCode { get; set; }
        [XmlElement(ElementName = "cost")]
        public string Cost { get; set; }
        [XmlElement(ElementName = "currency")]
        public Currency Currency { get; set; }
        [XmlElement(ElementName = "recieverName")]
        public string RecieverName { get; set; }
        [XmlElement(ElementName = "recieverLastName")]
        public string RecieverLastName { get; set; }
        [XmlElement(ElementName = "destBranchName")]
        public string DestBranchName { get; set; }
        [XmlElement(ElementName = "recieverDepositNumber")]
        public string RecieverDepositNumber { get; set; }
        [XmlElement(ElementName = "userReferenceNumber")]
        public string UserReferenceNumber { get; set; }
        [XmlElement(ElementName = "creationTime")]
        public string CreationTime { get; set; }
        [XmlElement(ElementName = "creationDate")]
        public string CreationDate { get; set; }
        [XmlElement(ElementName = "statusCode")]
        public string StatusCode { get; set; }
        [XmlElement(ElementName = "statusValue")]
        public string StatusValue { get; set; }
        [XmlElement(ElementName = "transactionChannelType")]
        public string TransactionChannelType { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "senderDepositNumber")]
        public string SenderDepositNumber { get; set; }
        [XmlElement(ElementName = "instructionId")]
        public string InstructionId { get; set; }
        [XmlElement(ElementName = "detail")]
        public string Detail { get; set; }
        [XmlElement(ElementName = "detailType")]
        public string DetailType { get; set; }
        [XmlElement(ElementName = "senderShahabCode")]
        public string SenderShahabCode { get; set; }
        [XmlElement(ElementName = "commissionDepositNumber")] 
        public string CommissionDepositNumber { get; set; }
        [XmlElement(ElementName = "commissionAmount")] 
        public string CommissionAmount { get; set; }
        [XmlElement(ElementName = "senderPostalCode")]
        public string SenderPostalCode { get; set; }
        [XmlElement(ElementName = "destBankName")]
        public string DestBankName { get; set; }
        [XmlElement(ElementName = "registrantCustomerNumber")]
        public string RegistrantCustomerNumber { get; set; }
        [XmlElement(ElementName = "fileUniqueIdentifier")]
        public string FileUniqueIdentifier { get; set; }
        [XmlElement(ElementName = "asyncTrackerId")]
        public string AsyncTrackerId { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "c2CReturnVOS")]
    public class C2CReturnVOS
    {
        [XmlElement(ElementName = "com.fanap.business.satna.valueobjects.C2CReturnVO")]
        public List<C2CReturnVO> C2CReturnVO { get; set; }
    }


    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.RegisterGroupC2CMessageServiceVO")]
    public class RegisterGroupC2CMessageServiceVO
    {
        [XmlElement(ElementName = "c2CReturnVOS")]
        public C2CReturnVOS C2CReturnVOS { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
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
