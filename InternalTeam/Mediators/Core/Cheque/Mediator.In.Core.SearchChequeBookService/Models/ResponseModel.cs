using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchChequeBookService.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.ChequeBookSearchReturnVO")]
    public class ChequeBookSearchReturnVO : GeneralVO
    {
        [XmlElement(ElementName = "requestCode")]
        public string RequestCode { get; set; }

        [XmlElement(ElementName = "issuerBranchCode")]
        public string IssuerBranchCode { get; set; }

        [XmlElement(ElementName = "numOfCheques")]
        public string NumOfCheques { get; set; }

        [XmlElement(ElementName = "issueDate")]
        public string IssueDate { get; set; }

        [XmlElement(ElementName = "chequeBookType")]
        public string ChequeBookType { get; set; }

        [XmlElement(ElementName = "firstChequeNumber")]
        public string FirstChequeNumber { get; set; }

        [XmlElement(ElementName = "lastChequeNumber")]
        public string LastChequeNumber { get; set; }

        [XmlElement(ElementName = "cashed")]
        public string Cashed { get; set; }

        [XmlElement(ElementName = "partialCashed")]
        public string PartialCashed { get; set; }

        [XmlElement(ElementName = "bounced")]
        public string Bounced { get; set; }

        [XmlElement(ElementName = "deposited")]
        public string Deposited { get; set; }

        [XmlElement(ElementName = "blocked")]
        public string Blocked { get; set; }

        [XmlElement(ElementName = "cancelled")]
        public string Cancelled { get; set; }

        [XmlElement(ElementName = "issued")]
        public string Issued { get; set; }

        [XmlElement(ElementName = "entered")]
        public string Entered { get; set; }

        [XmlElement(ElementName = "usable")]
        public string Usable { get; set; }

        [XmlElement(ElementName = "resolved")]
        public string Resolved { get; set; }

        [XmlElement(ElementName = "noAction")]
        public string NoAction { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.cheque.ChequeBookSearchReturnVO")]
        public List<ChequeBookSearchReturnVO> ChequeBookSearchReturnVO { get; set; }
    }
}