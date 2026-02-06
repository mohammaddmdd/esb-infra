using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.RemoveIctFractionalDepositInfo.Models
{
        [XmlRoot(ElementName = "com.fanap.service.ach.serviceobjects.ICTFractionalDepositInfoReturnVO")]
        public class ResponseModel : GeneralVO
        {
		[XmlElement(ElementName = "srcDepositNumber")]
        public string SrcDepositNumber { get; set; }
        [XmlElement(ElementName = "lastOperationCode")]
        public string LastOperationCode { get; set; }
        [XmlElement(ElementName = "applyDate")]
        public string ApplyDate { get; set; }
        [XmlElement(ElementName = "removeDate")]
        public string RemoveDate { get; set; }
        [XmlElement(ElementName = "billNumberFormat")]
        public string BillNumberFormat { get; set; }
        [XmlElement(ElementName = "docItemCommentFormat")]
        public string DocItemCommentFormat { get; set; }
        [XmlElement(ElementName = "pspCode")]
        public string PspCode { get; set; }      
    }
}

