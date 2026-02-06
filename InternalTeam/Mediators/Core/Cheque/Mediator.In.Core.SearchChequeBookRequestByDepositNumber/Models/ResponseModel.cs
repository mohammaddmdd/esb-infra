using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchChequeBookRequestByDepositNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeBookRequestVO")]
    public class ApiChequeBookRequestVO : GeneralVO
    {
        [XmlElement(ElementName = "committedDepositNumber")]
        public string CommittedDepositNumber { get; set; }
        [XmlElement(ElementName = "requestCode")]
        public string RequestCode { get; set; }
        [XmlElement(ElementName = "requestDate")]
        public string RequestDate { get; set; }
        [XmlElement(ElementName = "requestBranch")]
        public string RequestBranch { get; set; }
        [XmlElement(ElementName = "personnelCode")]
        public string PersonnelCode { get; set; }
        [XmlElement(ElementName = "chequeType")]
        public string ChequeType { get; set; }
        [XmlElement(ElementName = "chequeBookCount")]
        public string ChequeBookCount { get; set; }
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }
        [XmlElement(ElementName = "statusReasonCode")]
        public string StatusReasonCode { get; set; }
        [XmlElement(ElementName = "statusDescription")]
        public string StatusDescription { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class Response
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.sayad.ApiChequeBookRequestVO")]
        public List<ApiChequeBookRequestVO> ApiChequeBookRequestVO { get; set; }
    }
}