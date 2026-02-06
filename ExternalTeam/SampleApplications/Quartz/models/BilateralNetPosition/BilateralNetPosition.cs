using System.Xml.Serialization;

namespace Quartz.models.BilateralNetPosition
{
    [XmlRoot(ElementName = "BNP", Namespace = "hal:sct:1.0.0")]
    public class BilateralNetPosition
    {
        /// <summary>
        /// کد بیک یکی از بانک های عضو
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "hal:sct:1.0.0")]
        public string BIC { get; set; }

        /// <summary>
        ///  تعداد تمامی تراکنشهای وارده از بانک مورد نظر عددی
        /// </summary>
        [XmlElement(ElementName = "InflowCnt", Namespace = "hal:sct:1.0.0")]
        public string InflowCount { get; set; }

        /// <summary>
        /// جمع تمامی تراکنشهای وارده از بانک مورد نظر عددی
        /// </summary>
        [XmlElement(ElementName = "InflowSum", Namespace = "hal:sct:1.0.0")]
        public InflowSum InflowSum { get; set; }

        /// <summary>
        /// جمع تمامی تراکنشهای وارده از بانک مورد نظر عددی
        /// </summary>
        [XmlElement(ElementName = "OutflowCnt", Namespace = "hal:sct:1.0.0")]
        public string OutflowCount { get; set; }

        /// <summary>
        /// جمع تمامی تراکنشهای وارده از بانک مورد نظر عددی
        /// </summary>
        [XmlElement(ElementName = "OutflowSum", Namespace = "hal:sct:1.0.0")]
        public OutflowSum OutflowSum { get; set; }

        /// <summary>
        /// وضعیت نسبت به سایر بانک ها عددی همراه با علامت
        /// </summary>
        [XmlElement(ElementName = "BNP", Namespace = "hal:sct:1.0.0")]
        public BNPProp BNPProp { get; set; }
    }

    #region InflowSum

    [XmlRoot(ElementName = "InflowSum", Namespace = "hal:sct:1.0.0")]
    public class InflowSum
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    #endregion

    #region OutflowSum

    [XmlRoot(ElementName = "OutflowSum", Namespace = "hal:sct:1.0.0")]
    public class OutflowSum
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    #endregion

    #region BNPProp

    [XmlRoot(ElementName = "BNP", Namespace = "hal:sct:1.0.0")]
    public class BNPProp
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    #endregion
}
