using System.ComponentModel;
using System.Xml.Serialization;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
    [XmlRoot(ElementName = "Los", Namespace = "http://schemas.datacontract.org/2004/07/")]
    public class Los
    {
        [Description("تاریخ اعلام حادثه")]
        [XmlElement(ElementName = "HAncDte", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string HAncDte { get; set; }

        [Description("تاریخ پرداخت خسارت")]
        [XmlElement(ElementName = "HPayDte", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string HPayDte { get; set; }

        [Description("شماره حواله خسارت")]
        [XmlElement(ElementName = "LosCmpDocNo", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string LosCmpDocNo { get; set; }

        [Description("نوع خسارت پرداختی")]
        [XmlElement(ElementName = "LosTyp", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string LosTyp { get; set; }

        [Description("مبلغ خسارت پرداختی")]
        [XmlElement(ElementName = "PayAmnt", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public string PayAmnt { get; set; }
    }
}
