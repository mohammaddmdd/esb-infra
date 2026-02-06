using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels
{

    [XmlRoot(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class ErrorList
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
        public List<Error> Errors { get; set; }
    }
}
