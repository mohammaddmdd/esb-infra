using Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models.ResponseModels;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Dgt.Core.Tashilat.InquiryDemandDates.Models
{
    [XmlRoot(ElementName = "list")]
    public class Response
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.financialRegulatory.MoveToDemandsDatesVO")]
        public List<ResponseMoveToDemandsDatesVO> MoveToDemandsDatesVO { get; set; }
    }
}
