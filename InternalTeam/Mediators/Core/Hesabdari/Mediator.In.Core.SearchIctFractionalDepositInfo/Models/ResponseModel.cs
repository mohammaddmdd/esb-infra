using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchIctFractionalDepositInfo.Models
{
    [XmlRoot(ElementName = "com.fanap.service.ach.serviceobjects.ICTFractionalDepositInfoReturnVO")]
    public class ICTFractionalDepositInfoReturnVO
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

    [XmlRoot(ElementName = "ictFractionalDepositInfoReturnVOs")]
    public class IctFractionalDepositInfoReturnVOs
    {
        [XmlElement(ElementName = "com.fanap.service.ach.serviceobjects.ICTFractionalDepositInfoReturnVO")]
        public List<ICTFractionalDepositInfoReturnVO> ICTFractionalDepositInfoReturnVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.service.ach.serviceobjects.ICTFractionalDepositInfoSearchReturnVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "ictFractionalDepositInfoReturnVOs")]
        public IctFractionalDepositInfoReturnVOs IctFractionalDepositInfoReturnVOs { get; set; }
        [XmlElement(ElementName = "totalCount")]
        public string TotalCount { get; set; }

    }
}
