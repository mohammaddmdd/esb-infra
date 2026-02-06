using System.Xml.Serialization;

namespace Mediator.In.Core.LoadSystemOperations.Models
{


    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.LoadSystemOperationVO")]
    public class LoadSystemOperationVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "subSystemId")]
        public string SubSystemId { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "sequenceCode")]
        public string SequenceCode { get; set; }
    }

    [XmlRoot(ElementName = "systemOperationVOS")]
    public class SystemOperationVOS
    {
        [XmlElement(ElementName = "com.fanap.business.management.valueobjects.LoadSystemOperationVO")]
        public List<LoadSystemOperationVO> LoadSystemOperationVOList { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.LoadSystemOperationsResultVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "systemOperationVOS")]
        public SystemOperationVOS SystemOperationVOS { get; set; }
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
