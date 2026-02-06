using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.InquiryUsableElectronicCheque.Models.ResponseModels
{
    [XmlRoot(ElementName = "electronicUsableChequeDetailsVOS")]
    public class ResponseElectronicUsableCheque
    {
        [XmlElement(ElementName = "com.fanap.business.cheque.chakad.dto.ElectronicUsableChequeDetailsVO")]
        public List<ResponseElectronicUsableChequeDetail> ElectronicUsableChequeDetails { get; set; }
    }
}
