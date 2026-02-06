using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml;
using System.Xml.Serialization;

namespace Mediator.CIF.TransferByPayaWithDubbing
{

    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.CTRequestReturnResult")]
    public class CTRequestReturnResult 
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "transferMoneyBillNumber")]
        public string TransferMoneyBillNumber { get; set; }
        [XmlElement(ElementName = "endToEndId")]
        public string EndToEndId { get; set; }
        [XmlElement(ElementName = "registerDate")]
        public string RegisterDate { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; }
        [XmlElement(ElementName = "destinationIBAN")]
        public string DestinationIBAN { get; set; }
        [XmlElement(ElementName = "emailAddress")]
        public string EmailAddress { get; set; }
        [XmlElement(ElementName = "transferDescription")]
        public string TransferDescription { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "registrantBranchCode")]
        public string RegistrantBranchCode { get; set; }
        [XmlElement(ElementName = "dueDate")]
        public string DueDate { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "sourceDepositNumber")]
        public string SourceDepositNumber { get; set; }
        [XmlElement(ElementName = "senderReturnDepositNumber")]
        public string SenderReturnDepositNumber { get; set; }
        [XmlElement(ElementName = "registerTime")]
        public string RegisterTime { get; set; }
        [XmlElement(ElementName = "receiverFullName")]
        public string ReceiverFullName { get; set; }
        [XmlElement(ElementName = "fullName")]
        public string FullName { get; set; }
        [XmlElement(ElementName = "phoneNumber")]
        public string PhoneNumber { get; set; }
        [XmlElement(ElementName = "depositIBAN")]
        public string DepositIBAN { get; set; }
        [XmlElement(ElementName = "destinationBankCode")]
        public string DestinationBankCode { get; set; }
        [XmlElement(ElementName = "destinationBankName")]
        public string DestinationBankName { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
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
    [XmlRoot(ElementName = "cts")]
    public class Cts
    {
        [XmlElement(ElementName = "com.fanap.business.ach.valueobjects.CTRequestReturnResult")]
        public CTRequestReturnResult CTRequestReturnResult { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO")]
    public class ACHCreditTransferRegistrationVO:GeneralVO
    {
        [XmlElement(ElementName = "cts")]
        public Cts Cts { get; set; }                
    }
}