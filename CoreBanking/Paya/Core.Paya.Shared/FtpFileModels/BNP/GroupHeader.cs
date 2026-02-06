using System.Xml.Serialization;

namespace Core.Paya.Shared.FtpFileModels.BNP
{
    [XmlRoot(ElementName = "Hdr", Namespace = "hal:sct:1.0.0")]
    public class GroupHeader
    {
        /// <summary>
        /// شناسه فایل که بصورت بکتا توسط پایا تولید می شود 
        /// حداکثر 35 کاراکتر
        /// </summary>
        [XmlElement(ElementName = "DocId", Namespace = "hal:sct:1.0.0")]
        public string DocumentId { get; set; }

        /// <summary>
        /// تاریخ و زمان تولید فایل 
        /// پترن:
        /// YYYY-MM-DDThh:mm:ss
        /// </summary>
        [XmlElement(ElementName = "Timestamp", Namespace = "hal:sct:1.0.0")]
        public string Timestamp { get; set; }

        /// <summary>
        /// مقدار ثابت 
        /// ACH
        /// </summary>
        [XmlElement(ElementName = "PaySys", Namespace = "hal:sct:1.0.0")]
        public string PaySys { get; set; }

        /// <summary>
        /// بیک بانک دریافت کننده فایل
        /// </summary>
        [XmlElement(ElementName = "BIC", Namespace = "hal:sct:1.0.0")]
        public string BIC { get; set; }

        /// <summary>
        /// برابر با مقادیر زیر:
        /// settlement - informative
        /// </summary>
        [XmlElement(ElementName = "Type", Namespace = "hal:sct:1.0.0")]
        public string Type { get; set; }

        /// <summary>
        /// تاریخ روز کاری
        /// </summary>
        [XmlElement(ElementName = "BusinessDay", Namespace = "hal:sct:1.0.0")]
        public string BusinessDay { get; set; }

        /// <summary>
        /// شماره چرخه عددی
        /// </summary>
        [XmlElement(ElementName = "SettlementNdx", Namespace = "hal:sct:1.0.0")]
        public string SettlementNdx { get; set; }

        /// <summary>
        /// میران بدهکاری یا بستانکاری بانک در سامانه پایا در یک چرخه  
        /// </summary>
        [XmlElement(ElementName = "MNP", Namespace = "hal:sct:1.0.0")]
        public MNP MNP { get; set; }

        /// <summary>
        /// میران بدهکاری یا بستانکاری بانک در سامانه پایا در یک چرخه  
        /// </summary>
        [XmlElement(ElementName = "MNP-considering-CAP", Namespace = "hal:sct:1.0.0")]
        public MNPconsideringCAP MNPconsideringCAP { get; set; }

        /// <summary>
        /// حداکثر مبلغی که بانک می تواند در یک چرخه پایا بدهکار شود
        /// </summary>
        [XmlElement(ElementName = "MNP-CAP", Namespace = "hal:sct:1.0.0")]
        public MNPCAP MNPCAP { get; set; }

        /// <summary>
        /// تعداد تراکنش و مجموع مبالغ دریافتی از پایا و ارسالی به پایا
        /// </summary>
        [XmlElement(ElementName = "Position", Namespace = "hal:sct:1.0.0")]
        public Position Position { get; set; }
    }

    #region Position

    [XmlRoot(ElementName = "Position", Namespace = "hal:sct:1.0.0")]
    public class Position
    {
        /// <summary>
        /// دریافتی از پایا
        /// </summary>
        [XmlElement(ElementName = "Credit", Namespace = "hal:sct:1.0.0")]
        public Credit Credit { get; set; }

        /// <summary>
        /// ارسالی به پایا
        /// </summary>
        [XmlElement(ElementName = "Debit", Namespace = "hal:sct:1.0.0")]
        public Debit Debit { get; set; }
    }

    [XmlRoot(ElementName = "Credit", Namespace = "hal:sct:1.0.0")]
    public class Credit
    {
        /// <summary>
        ///  تعداد دریافتی از پایا
        /// </summary>
        [XmlElement(ElementName = "Count", Namespace = "hal:sct:1.0.0")]
        public string Count { get; set; }

        /// <summary>
        /// مجموع دریافتی از پایا
        /// </summary>
        [XmlElement(ElementName = "Sum", Namespace = "hal:sct:1.0.0")]
        public Sum Sum { get; set; }
    }

    [XmlRoot(ElementName = "Debit", Namespace = "hal:sct:1.0.0")]
    public class Debit
    {
        /// <summary>
        /// تعداد ارسالی به پایا
        /// </summary>
        [XmlElement(ElementName = "Count", Namespace = "hal:sct:1.0.0")]
        public string Count { get; set; }

        /// <summary>
        /// مجموع ارسالی به پایا
        /// </summary>
        [XmlElement(ElementName = "Sum", Namespace = "hal:sct:1.0.0")]
        public Sum Sum { get; set; }
    }

    [XmlRoot(ElementName = "Sum", Namespace = "hal:sct:1.0.0")]
    public class Sum
    {
        /// <summary>
        /// مقدار ثابت 
        /// IRR
        /// </summary>
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }

    #endregion

    #region NMP

    [XmlRoot(ElementName = "MNP", Namespace = "hal:sct:1.0.0")]
    public class MNP
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    #endregion

    #region MNPconsideringCAP

    [XmlRoot(ElementName = "MNP-considering-CAP", Namespace = "hal:sct:1.0.0")]
    public class MNPconsideringCAP
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    #endregion

    #region MNPCAP

    [XmlRoot(ElementName = "MNP-CAP", Namespace = "hal:sct:1.0.0")]
    public class MNPCAP
    {
        [XmlAttribute(AttributeName = "Ccy")]
        public string Ccy { get; set; }
        [XmlText]
        public string Text { get; set; }
    }

    #endregion
}
