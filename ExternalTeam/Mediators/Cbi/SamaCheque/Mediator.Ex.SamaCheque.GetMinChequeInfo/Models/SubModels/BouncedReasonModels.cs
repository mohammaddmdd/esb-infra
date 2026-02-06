using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetMinChequeInfo.Models.SubModels
{
    [XmlRoot(ElementName = "BouncedReason", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
    public class BouncedReasonResponse
    {
        [XmlElement(ElementName = "int", Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
        public List<long?> Int { get; set; }
    }
}
