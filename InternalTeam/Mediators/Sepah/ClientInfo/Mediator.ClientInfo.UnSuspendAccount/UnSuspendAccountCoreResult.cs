using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Mediator.ClientInfo.UnSuspendAccount
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.BlockOrUnblockAccountInfoVO")]
    public class BlockOrUnblockAccountInfoVO {
	[XmlElement(ElementName = "traceNumber")]
    public string TraceNumber { get; set; }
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