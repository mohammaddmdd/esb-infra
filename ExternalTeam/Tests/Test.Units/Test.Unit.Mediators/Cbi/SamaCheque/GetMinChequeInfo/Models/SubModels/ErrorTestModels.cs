using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels
{


    [XmlRoot(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class ErrorListResponseTest
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public List<ErrorResponseTest> Error { get; set; }
    }


    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class ErrorResponseTest
    {
        [XmlElement(ElementName = "ErrorCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string ErrorCode { get; set; }

        [XmlElement(ElementName = "Field", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public string Field { get; set; }
    }
}
