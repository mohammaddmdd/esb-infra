using System.Xml.Serialization;

namespace Quartz.models._002
{
    [XmlRoot(ElementName = "OrgnlGrpInfAndSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
    public class OriginalGroupInformationAndStatus
    {
        /// <summary>
        /// نام فایل اصلی
        /// </summary>
        [XmlElement(ElementName = "NtwkFileNm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string NetworkFileName { get; set; }
       
        /// <summary>
        /// استاندارد نوع فایل
        /// </summary>
        [XmlElement(ElementName = "OrgnlMsgNmId", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string OriginalMessageNameIdentification { get; set; }

        /// <summary>
        /// تاریخ و زمان مندرج در فایل اصلی
        /// پترن:
        /// YYYY-MM-DDThh:mm:ss
        /// </summary>
        [XmlElement(ElementName = "OrgnlCreDtTm", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string OriginalCreateDateTime { get; set; }
       
        /// <summary>
        /// کد بیک بانک ارسال کننده فایل
        /// </summary>
        [XmlElement(ElementName = "FileOrgtr", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string FileOrgtr { get; set; }
       
        /// <summary>
        /// تعداد تراکنش های فایل اصلی
        /// </summary>
        [XmlElement(ElementName = "OrgnlNbOfTxs", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string OriginalNumberOfTransactions { get; set; }
       
        /// <summary>
        /// مجموع مبالغ تراکنش های فایل اصلی
        /// </summary>
        [XmlElement(ElementName = "OrgnlCtrlSum", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string OriginalControlSum{ get; set; }
        
        /// <summary>
        /// وضعیت پذیرش یا عدم پذیرش فایل
        /// تایید صحت فایل
        /// RCVD
        /// مردود شدن فایل
        /// RJCT
        /// </summary>
        [XmlElement(ElementName = "GrpSts", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public string GroupStatus { get; set; }
       
        /// <summary>
        /// شرح خطای فایل
        /// </summary>
        [XmlElement(ElementName = "StsRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public StatusReasonInfo StatusReasonInformation { get; set; }


        #region StatusReasonInformation

        [XmlRoot(ElementName = "StsRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public class StatusReasonInfo
        {
            [XmlElement(ElementName = "StsRsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
            public StatusReason StatusReason { get; set; }

            /// <summary>
            /// شرح خطا
            /// </summary>
            [XmlElement(ElementName = "AddtlStsRsnInf", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
            public string AddtlStsRsnInf { get; set; }
        }

        [XmlRoot(ElementName = "StsRsn", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
        public class StatusReason
        {
            [XmlElement(ElementName = "Cd", Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.002.001.02")]
            public string Code { get; set; }
        }
      
        #endregion
    }
}
