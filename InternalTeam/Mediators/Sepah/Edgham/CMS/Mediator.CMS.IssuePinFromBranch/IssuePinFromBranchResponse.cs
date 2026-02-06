using ServiceBus.ApiGateway.Core.Business.Cms;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.CMS.IssuePinFromBranch
{

	[XmlRoot(ElementName="com.fanap.cms.service.valueobjects.CardPinVO")]
	public class IssuePinFromBranchResponse : CmsBaseResponseObject
    {
		//[XmlElement(ElementName="rsCode")]
		//public string RsCode { get; set; }
		[XmlElement(ElementName="message")]
		public string Message { get; set; }
		//[XmlElement(ElementName="inputData")]
		//public string InputData { get; set; }
		[XmlElement(ElementName="coreRSCode")]
		public string CoreRSCode { get; set; }
		[XmlElement(ElementName="pin")]
		public string Pin { get; set; }
	}

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class ResponseVO : CmsBaseResponseObject
    {
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }

}
