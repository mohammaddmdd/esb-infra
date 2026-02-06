using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.InquiryUsableElectronicChequeV2.Models
{
    [XmlRoot(ElementName = "com.fanap.business.cheque.chakad.dto.ElectronicUsableChequeDetailsVO")]
    public class ElectronicUsableChequeDetailsVO
    {
        [XmlElement(ElementName = "sayadNum")]
        public string SayadNum { get; set; }
        [XmlElement(ElementName = "seriesNumber")]
        public string SeriesNumber { get; set; }
        [XmlElement(ElementName = "serialNumber")]
        public string SerialNumber { get; set; }
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
    }

    [XmlRoot(ElementName = "electronicUsableChequeDetailsVOS")]
    public class ElectronicUsableChequeDetailsVOS
    {
        [XmlElement(ElementName = "com.fanap.business.cheque.chakad.dto.ElectronicUsableChequeDetailsVO")]
        public List<ElectronicUsableChequeDetailsVO> ElectronicUsableChequeDetailsVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.cheque.chakad.dto.ElectronicUsableChequeListReturnVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "electronicUsableChequeDetailsVOS")]
        public ElectronicUsableChequeDetailsVOS ElectronicUsableChequeDetailsVOS { get; set; }

    }
}