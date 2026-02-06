using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.In.Core.ManageLastCirculation.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.TopTenCirculationVO")]
    public class TopTenCirculationVO
    {
        [XmlElement(ElementName = "transactionNumber")]
        public string TransactionNumber { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
        [XmlElement(ElementName = "accountAmount")]
        public string AccountAmount { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "debtor")]
        public string Debtor { get; set; }
    }

    [XmlRoot(ElementName = "topTenCirculationVOs")]
    public class TopTenCirculationVOs
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.TopTenCirculationVO")]
        public List<TopTenCirculationVO> TopTenCirculationVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.TopTenCirculationReturnVO")]
    public class TopTenCirculationReturnVO
    {
        [XmlElement(ElementName = "topTenCirculationVOs")]
        public TopTenCirculationVOs TopTenCirculationVOs { get; set; }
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

}
