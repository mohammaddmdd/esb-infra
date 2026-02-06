using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.UpdateIlcCreditService.Models
{
    public interface IResponseModel { }
    [XmlRoot(ElementName = "list")]
    public class ResponseModelTest: IResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.UpdateIlcCreditVO")]
        public UpdateIlcCreditVO UpdateIlcCreditVO { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.UpdateIlcCreditVO")]
    public class UpdateIlcCreditVO
    {
        [XmlElement(ElementName = "creditNumber")]
        public string CreditNumber { get; set; }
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
