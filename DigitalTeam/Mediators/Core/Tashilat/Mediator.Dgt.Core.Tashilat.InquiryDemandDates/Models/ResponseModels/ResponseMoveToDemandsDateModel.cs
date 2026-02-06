using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models.ResponseModels
{
    [XmlRoot(ElementName = "moveToDemandsDate")]
    public class ResponseMoveToDemandsDate
    {
        [XmlElement(ElementName = "string")]
        public List<string> MoveToDemandsDateItems { get; set; }
    }
}
