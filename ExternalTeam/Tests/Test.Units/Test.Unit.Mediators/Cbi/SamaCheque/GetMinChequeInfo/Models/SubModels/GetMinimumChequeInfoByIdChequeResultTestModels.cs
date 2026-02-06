
using System;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels
{

    [XmlRoot(ElementName = "GetMinimumChequeInfoByIdChequeResult", Namespace = "http://tempuri.org/")]
    public class GetMinimumChequeInfoByIdChequeResultTest
    {
        [XmlElement(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public ErrorListResponseTest ErrorList { get; set; }

        [XmlElement(ElementName = "IsValid", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public bool IsValid { get; set; }


        [XmlElement(ElementName = "RequestInfo", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string RequestInfo { get; set; }

        [XmlElement(ElementName = "Cheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public ChequeResponseTest Cheque { get; set; }

        [XmlElement(ElementName = "ClearDate", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string ClearDate { get; set; }

        [XmlElement(ElementName = "IsCleared", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public bool IsCleared { get; set; }

        [XmlElement(ElementName = "RequestDateTime", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public DateTime? RequestDateTime { get; set; }
    }
}
