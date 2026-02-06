using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetCoveredBranch.Models
{

    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.BranchesInfoServiceVO")]
    public class BranchesInfoServiceVO
    {
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }
        [XmlElement(ElementName = "phoneNumber")]
        public string PhoneNumber { get; set; }
        [XmlElement(ElementName = "postalCode")]
        public string PostalCode { get; set; }
        [XmlElement(ElementName = "samCode")]
        public string SamCode { get; set; }
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
    }

    [XmlRoot(ElementName = "branchesInfoServiceVOList")]
    public class BranchesInfoServiceVOList
    {
        [XmlElement(ElementName = "com.fanap.business.management.valueobjects.BranchesInfoServiceVO")]
        public List<BranchesInfoServiceVO> BranchesInfoServiceVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.BranchesInfoServiceResultVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "branchesInfoServiceVOList")]
        public BranchesInfoServiceVOList BranchesInfoServiceVOList { get; set; }

    }
}
