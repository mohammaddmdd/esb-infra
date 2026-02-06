using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.PersonnelAccessibleUsecase.Models
{
    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.SharedSystemOperationVO")]
    public class SharedSystemOperationVO
    {
        [XmlElement(ElementName = "sequenceCode")]
        public string SequenceCode { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
    }
    [XmlRoot(ElementName = "accessibleUseCaseServiceVOList")]
    public class AccessibleUseCaseServiceVOList
    {
        [XmlElement(ElementName = "com.fanap.business.management.valueobjects.SharedSystemOperationVO")]
        public List<SharedSystemOperationVO> SharedSystemOperationVO { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.AccessibleUseCaseOfPersonnelServiceResultVO")]
    public class Response
    {
        [XmlElement(ElementName = "accessibleUseCaseServiceVOList")]
        public AccessibleUseCaseServiceVOList AccessibleUseCaseServiceVOList { get; set; }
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
