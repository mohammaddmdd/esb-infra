using System.Xml.Serialization;

namespace Quartz.models.BilateralNetPosition
{
    /// <summary>
    /// اطلاعات تسویه
    /// BNP
    /// </summary>
    [XmlRoot(ElementName = "Doc", Namespace = "hal:sct:1.0.0")]
    public class DocBNP
    {
        /// <summary>
        /// سرآیند دستور پرداخت برگشتی
        /// بازای تمام بانک ها یکبار تعریف می شود
        /// </summary>
        [XmlElement(ElementName = "Hdr", Namespace = "hal:sct:1.0.0")]
        public Header Hdr { get; set; }

        /// <summary>
        /// اطلاعات تسویه بانک نسبت به سایر بانک های پایا
        /// BNP
        /// </summary>
        [XmlElement(ElementName = "BNP", Namespace = "hal:sct:1.0.0")]
        public List<BilateralNetPosition> BilateralNetPositions { get; set; }      
    } 
}
