using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Mediator.Ex.Core.GetBankCertInfo.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.NotRegisterDepositInfoReturnVO")]
    public class Response : GeneralVO
    {
        [XmlElement(ElementName = "notRegisterDepositInfoVO")]
        public NotRegisterDepositInfoVO NotRegisterDepositInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "notRegisterDepositInfoVO")]
    public class NotRegisterDepositInfoVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }


        [XmlElement(ElementName = "certificationId")]
        public string CertificationId { get; set; }


        [XmlElement(ElementName = "accessNumber")]
        public string AccessNumber { get; set; }


        [XmlElement(ElementName = "bankID")]
        public string BankID { get; set; }


        [XmlElement(ElementName = "bankName")]
        public string BankName { get; set; }


        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }


        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }


        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }


        [XmlElement(ElementName = "persianDate")]
        public string PersianDate { get; set; }


        [XmlElement(ElementName = "company")]
        public string Company { get; set; }


        [XmlElement(ElementName = "shebaID")]
        public string ShebaID { get; set; }


        [XmlElement(ElementName = "responseCode")]
        public string ResponseCode { get; set; }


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
}
