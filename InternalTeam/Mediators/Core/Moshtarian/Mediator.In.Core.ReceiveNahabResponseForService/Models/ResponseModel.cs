using System.Xml.Serialization;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ReceiveNahabResponseForService.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.ReceiveNahabResponseInfo")]
    public class ReceiveNahabResponseInfo
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "errorCode")]
        public string ErrorCode { get; set; }
        [XmlElement(ElementName = "errorDescription")]
        public string ErrorDescription { get; set; }
        [XmlElement(ElementName = "requestStatus")]
        public string RequestStatus { get; set; }
        [XmlElement(ElementName = "requestStatusId")]
        public string RequestStatusId { get; set; }
        [XmlElement(ElementName = "shahabCode")]
        public string ShahabCode { get; set; }
        [XmlElement(ElementName = "responseDate")]
        public string ResponseDate { get; set; }
        [XmlElement(ElementName = "responseTime")]
        public string ResponseTime { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "responseInfoList")]
    public class ResponseInfoList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.ReceiveNahabResponseInfo")]
        public List<ReceiveNahabResponseInfo> ReceiveNahabResponseInfo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.ReceivedNahabResponseVO")]
    public class ReceivedNahabResponseVO : GeneralVO
    {
        [XmlElement(ElementName = "responseInfoList")]
        public ResponseInfoList ResponseInfoList { get; set; }
    }
}