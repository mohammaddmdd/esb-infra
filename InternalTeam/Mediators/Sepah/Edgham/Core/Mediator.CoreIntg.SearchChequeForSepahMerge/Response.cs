using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.CoreIntg.SearchChequeForSepahMerge
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.cheque.ChequeSearchForMergeVO")]
    public class ChequeSearchForMergeVO : GeneralVO
    {
        [XmlElement(ElementName = "chequeState")]
        public long ChequeState { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "blockReason")]
        public string BlockReason { get; set; }
        [XmlElement(ElementName = "bounceReason")]
        public string BounceReason { get; set; }

        //[XmlElement(ElementName = "rsCode")]
        //public string RsCode { get; set; }
        //[XmlElement(ElementName = "otherValues")]
        //public string OtherValues { get; set; }
        //[XmlElement(ElementName = "errorMessage")]
        //public string ErrorMessage { get; set; }
        //[XmlElement(ElementName = "responseTimeMillis")]
        //public string ResponseTimeMillis { get; set; }
        //[XmlElement(ElementName = "requestDateTime")]
        //public string RequestDateTime { get; set; }
        //[XmlElement(ElementName = "responseDateTime")]
        //public string ResponseDateTime { get; set; }
    }
}