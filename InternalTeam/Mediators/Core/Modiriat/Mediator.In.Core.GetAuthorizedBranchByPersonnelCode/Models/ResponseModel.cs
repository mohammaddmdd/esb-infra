using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAuthorizedBranchByPersonnelCode.Models
{


    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.GetPersonnelBranchServiceVO")]
    public class GetPersonnelBranchServiceVO
    {
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "personnelBranchVOList")]
        public PersonnelBranchVOList PersonnelBranchVOList { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.PersonnelBranchVO")]
    public class PersonnelBranchVO
    {
        [XmlElement(ElementName = "activePersonnelInBranch")]
        public string ActivePersonnelInBranch { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
    }

    [XmlRoot(ElementName = "personnelBranchVOList")]
    public class PersonnelBranchVOList
    {
        [XmlElement(ElementName = "com.fanap.business.management.valueobjects.PersonnelBranchVO")]
        public List<PersonnelBranchVO> PersonnelBranchVO { get; set; }
    }
}
