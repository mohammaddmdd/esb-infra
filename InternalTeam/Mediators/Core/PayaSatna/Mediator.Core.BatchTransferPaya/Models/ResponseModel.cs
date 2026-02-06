using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.BatchTransferPaya.Models
{
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.CTRequestReturnResult")]
    public class CTRequestReturnResult
    {
        [XmlElement(ElementName = "id")]
        public long Id { get; set; }
        [XmlElement(ElementName = "transferMoneyBillNumber")]
        public string TransferMoneyBillNumber { get; set; }
        [XmlElement(ElementName = "endToEndId")]
        public string EndToEndId { get; set; }
        [XmlElement(ElementName = "registerDate")]
        public string RegisterDate { get; set; }
        [XmlElement(ElementName = "manualId")]
        public string ManualId { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; }
        [XmlElement(ElementName = "mobileNumber")]
        public string MobileNumber { get; set; }
        [XmlElement(ElementName = "destinationIBAN")]
        public string DestinationIBAN { get; set; }
        [XmlElement(ElementName = "transferDescription")]
        public string TransferDescription { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "registrantBranchCode")]
        public string RegistrantBranchCode { get; set; }
        [XmlElement(ElementName = "dueDate")]
        public string DueDate { get; set; }
        [XmlElement(ElementName = "amount")]
        public decimal Amount { get; set; }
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
        [XmlElement(ElementName = "detailType")]
        public string DetailType { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "shahabCode")]
        public string ShahabCode { get; set; }
        [XmlElement(ElementName = "commissionDepositNumber")]
        public string CommissionDepositNumber { get; set; }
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
        public List<CTRequestReturnResult> CTRequestReturnResult { get; set; }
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
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "", IsNullable = false)]
    public partial class otherValues
    {
        public string GetValue(string name)
        {
            return entry != null && entry.Any(b => b.@string.Length == 2 && b.@string[0] == name)
                ? entry.SingleOrDefault(b => b.@string[0] == name)?.@string[1]
                : "";
        }
        private otherValuesEntry[] entryField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("entry")]
        public otherValuesEntry[] entry
        {
            get
            {
                return this.entryField;
            }
            set
            {
                this.entryField = value;
            }
        }
    }

    /// <remarks/>
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
    public partial class otherValuesEntry
    {

        private string[] stringField;

        private object nullField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("string")]
        public string[] @string
        {
            get
            {
                return this.stringField;
            }
            set
            {
                this.stringField = value;
            }
        }

        /// <remarks/>
        public object @null
        {
            get
            {
                return this.nullField;
            }
            set
            {
                this.nullField = value;
            }
        }
    }
}

