using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.CIF.PayaTransferMoney
{

    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.CTRequestReturnResult")]
    public class CTRequestReturnResult //: GeneralVO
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
    public class ACHCreditTransferRegistrationVO
    {
        [XmlElement(ElementName = "cts")]
        public Cts Cts { get; set; }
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






















    //[Serializable()]
    //[DesignerCategory("code")]
    //[XmlType(AnonymousType = true)]
    //[XmlRoot("com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO", Namespace = "", IsNullable = false)]
    //public partial class ACHCreditTransferRegistrationVO : GeneralVO
    //{
    //    public ACHCreditTransferRegistrationVOCts cts { get; set; }
    //}

    //[Serializable()]
    //[DesignerCategory("code")]
    //[XmlType(AnonymousType = true)]
    //public partial class ACHCreditTransferRegistrationVOCts
    //{
    //    [XmlElement("com.fanap.business.ach.valueobjects.CTRequestReturnResult")]
    //    public CTRequestReturnResult CTRequestReturnResult { get; set; }
    //}

    //[Serializable()]
    //[DesignerCategory("code")]
    //[XmlType(AnonymousType = true)]
    //public partial class CTRequestReturnResult : GeneralVO
    //{
    //    public ulong id { get; set; }
    //    public string transferMoneyBillNumber { get; set; }
    //    public ulong endToEndId { get; set; }
    //    public string registerDate { get; set; }
    //    public string address { get; set; }
    //    public int customerNumber { get; set; }
    //    public uint postalCode { get; set; }
    //    public string destinationIBAN { get; set; }
    //    public string emailAddress { get; set; }
    //    public string transferDescription { get; set; }
    //    public ulong nationalCode { get; set; }
    //    public byte registrantBranchCode { get; set; }
    //    public string dueDate { get; set; }
    //    public long amount { get; set; }
    //    public string sourceDepositNumber { get; set; }
    //    public string senderReturnDepositNumber { get; set; }
    //    public string registerTime { get; set; }
    //    public string receiverFullName { get; set; }
    //    public string fullName { get; set; }
    //    public string phoneNumber { get; set; }
    //    public string depositIBAN { get; set; }
    //    public byte destinationBankCode { get; set; }
    //    public string destinationBankName { get; set; }
    //    public string state { get; set; }
    //    public object requestId { get; set; }
    //}   
}
