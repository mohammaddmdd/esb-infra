using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Core.LoadCitiesInIlcCreditService.Models
{

    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditCityVO")]
    public class IlcCreditCityVO
    {
        [XmlElement(ElementName = "cityId")]
        public long CityId { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditCityVO")]
        public List<IlcCreditCityVO> IlcCreditCityVO { get; set; }
    }

}
