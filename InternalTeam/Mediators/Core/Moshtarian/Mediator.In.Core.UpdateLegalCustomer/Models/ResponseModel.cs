using System.Xml.Serialization;

namespace Mediator.In.Core.UpdateLegalCustomer.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "updateCellPhoneVerificationStatus")]
        public string UpdateCellPhoneVerificationStatus { get; set; }

        [XmlElement(ElementName = "verifiedCellPhoneNumber")]
        public string VerifiedCellPhoneNumber { get; set; }

        [XmlElement(ElementName = "isEnable")]
        public string IsEnable { get; set; }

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
