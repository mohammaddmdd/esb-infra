using System.ComponentModel;
using System.Xml.Serialization;

namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models.SubModels
{
    public class BarnamehInformationResult
    {
        [Description("شماره بارنامه")]
        public string WayBillNumber { get; set; }

        [Description("سریال بارنامه")]
        public string WayBillSerial { get; set; }

        [Description("ﺗﺎرﯾﺦ ﺑﺎرﻧﺎﻣﻪ")]
        public string WayBillDate { get; set; }

        [Description("شماره")]
        public string BLNumber { get; set; }

        public static BarnamehInformationResult Set(BarnamehInformationResponse response)
        {
            if (response == null) return null;

            return new BarnamehInformationResult
            {
                WayBillNumber = response.WayBillNumber,
                WayBillSerial = response.WayBillSerial,
                WayBillDate = response.WayBillDate,
                BLNumber = response.BLNumber
            };
        }
    }

    [XmlRoot(ElementName = "BarnamehInformation", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
    public class BarnamehInformationResponse
    {
        [XmlElement(ElementName = "BLNumber", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string BLNumber { get; set; }

        [XmlElement(ElementName = "wayBillDate", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string WayBillDate { get; set; }

        [XmlElement(ElementName = "wayBillNumber", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string WayBillNumber { get; set; }

        [XmlElement(ElementName = "wayBillSerial", Namespace = "http://schemas.datacontract.org/2004/07/Common.DTOs.SI.CompanyServiceDTOs")]
        public string WayBillSerial { get; set; }
    }
}
