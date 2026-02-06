using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Tashilat.ChangeLoanFileBranch.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.ChangeLoanFileBranchVO")]
    public class ChangeLoanFileBranchVO
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }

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

    [XmlRoot(ElementName = "list")]
    public class ResponseModelTest
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.ChangeLoanFileBranchVO")]
        public ChangeLoanFileBranchVO ChangeLoanFileBranchVO { get; set; }
    }
}
