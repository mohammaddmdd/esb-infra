using System.Xml.Serialization;

namespace Mediator.In.Core.InquiryUsableElectronicCheque.Models.ResponseModels
{
    [XmlRoot(ElementName = "com.fanap.business.cheque.chakad.dto.ElectronicUsableChequeDetailsVO")]
    public class ResponseElectronicUsableChequeDetail
    {
        [XmlElement(ElementName = "sayadNum")]
        public string SayadNum { get; set; }

        [XmlElement(ElementName = "serialNumber")]
        public string SerialNumber { get; set; }

        [XmlElement(ElementName = "seriesNumber")]
        public string SeriesNumber { get; set; }

        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
    }
}
