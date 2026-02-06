using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Cms.GetOrganizationBatchChargeReport.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.OrganizationBatchCharge")]
    public class OrganizationBatchCharge
    {
        [XmlElement(ElementName = "batchId")]
        public string BatchId { get; set; }

        [XmlElement(ElementName = "totalAmount")]
        public string TotalAmount { get; set; }

        [XmlElement(ElementName = "applyDate")]
        public string ApplyDate { get; set; }

        [XmlElement(ElementName = "applyTime")]
        public string ApplyTime { get; set; }

        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }

        [XmlElement(ElementName = "accountTypeDesc")]
        public string AccountTypeDesc { get; set; }
    }

    [XmlRoot(ElementName = "batchChargeList")]
    public class BatchChargeList
    {
        [XmlElement(ElementName = "com.fanap.cms.service.valueobjects.OrganizationBatchCharge")]
        public List<OrganizationBatchCharge> OrganizationBatchCharge { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.OrganizationBatchChargeReport")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "serviceRsCode")]
        public string ServiceRsCode { get; set; }

        [XmlElement(ElementName = "serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }

        [XmlElement(ElementName = "batchChargeList")]
        public BatchChargeList BatchChargeList { get; set; }

        [XmlElement(ElementName = "organizationName")]
        public string OrganizationName { get; set; }
    }
}
