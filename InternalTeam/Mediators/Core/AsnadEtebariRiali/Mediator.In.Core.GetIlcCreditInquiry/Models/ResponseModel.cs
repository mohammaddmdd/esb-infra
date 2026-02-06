using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetIlcCreditInquiry.Models
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.InquiryIlcCreditVO")]
    public class InquiryIlcCreditVO : GeneralVO
    {
        [XmlElement(ElementName = "createBranchCode")]
        public string CreateBranchCode { get; set; }
        [XmlElement(ElementName = "createBranchName")]
        public string CreateBranchName { get; set; }
        [XmlElement(ElementName = "receiveBranchName")]
        public string ReceiveBranchName { get; set; }
        [XmlElement(ElementName = "totalWorth")]
        public string TotalWorth { get; set; }
        [XmlElement(ElementName = "startDate")]
        public string StartDate { get; set; }
        [XmlElement(ElementName = "expiryDate")]
        public string ExpiryDate { get; set; }
        [XmlElement(ElementName = "creditTypeName")]
        public string CreditTypeName { get; set; }
        [XmlElement(ElementName = "beneficiaryName")]
        public string BeneficiaryName { get; set; }
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.InquiryIlcCreditVO")]
        public InquiryIlcCreditVO InquiryIlcCreditVOs { get; set; }
    }
}