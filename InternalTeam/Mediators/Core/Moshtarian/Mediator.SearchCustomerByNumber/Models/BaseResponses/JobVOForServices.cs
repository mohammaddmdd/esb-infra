using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.SearchCustomerByNumber.Models.BaseResponses
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.JobVOForService")]
    public class JobVOForService
    {
        [XmlElement(ElementName = "jobTypeValue")]
        public string JobTypeValue { get; set; }

        [XmlElement(ElementName = "jobTypeCode")]
        public string JobTypeCode { get; set; }

        [XmlElement(ElementName = "jobStatusValue")]
        public string JobStatusValue { get; set; }

        [XmlElement(ElementName = "jobStatusCode")]
        public string JobStatusCode { get; set; }

        [XmlElement(ElementName = "jobDescription")]
        public string JobDescription { get; set; }
    }

    [XmlRoot(ElementName = "jobVOForServices")]
    public class JobVOForServices
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.JobVOForService")]
        public List<JobVOForService> JobVOForService { get; set; }
    }
}