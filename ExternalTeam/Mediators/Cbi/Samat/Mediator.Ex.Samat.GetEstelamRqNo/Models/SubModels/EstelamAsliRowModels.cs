using System.Xml.Serialization;

namespace Mediator.Ex.Samat.GetEstelamRqNo.Models.SubModels
{
    public class EstelamAsliRowMain
    {
        [XmlElement(ElementName = "AmBedehiKol", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmBedehiKol { get; set; }

        [XmlElement(ElementName = "AmBenefit", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmBenefit { get; set; }
        
        [XmlElement(ElementName = "AmEltezam", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmEltezam { get; set; }

        [XmlElement(ElementName = "AmMashkuk", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmMashkuk { get; set; }

        [XmlElement(ElementName = "AmMoavagh", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmMoavagh { get; set; }

        [XmlElement(ElementName = "AmOriginal", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmOriginal { get; set; }

        [XmlElement(ElementName = "AmSarResid", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmSarResid { get; set; }

        [XmlElement(ElementName = "AmSukht", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmSukht { get; set; }

        [XmlElement(ElementName = "AmTahod", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmTahod { get; set; }

        [XmlElement(ElementName = "ArzCode", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ArzCode { get; set; }

        [XmlElement(ElementName = "BankCode", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string BankCode { get; set; }

        [XmlElement(ElementName = "DasteBandi", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string DasteBandi { get; set; }

        [XmlElement(ElementName = "Date", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Date { get; set; }

        [XmlElement(ElementName = "DateSarResid", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string DateSarResid { get; set; }

        [XmlElement(ElementName = "HadafAzDaryaft", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string HadafAzDaryaft { get; set; }

        [XmlElement(ElementName = "MainIdNo", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string MainIdNo { get; set; }

        [XmlElement(ElementName = "MainName", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string MainName { get; set; }

        [XmlElement(ElementName = "PlaceCdMasraf", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string PlaceCdMasraf { get; set; }

        [XmlElement(ElementName = "RequestNum", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string RequestNum { get; set; }

        [XmlElement(ElementName = "RequstType", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string RequstType { get; set; }

        [XmlElement(ElementName = "RsrcTamin", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string RsrcTamin { get; set; }

        [XmlElement(ElementName = "ShobeCode", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ShobeCode { get; set; }

        [XmlElement(ElementName = "ShobeName", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ShobeName { get; set; }

        [XmlElement(ElementName = "Type", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Type { get; set; }
    }

    [XmlRoot(ElementName = "EstelamAsliRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamAsliRowOldResponse : EstelamAsliRowMain
    {
        [XmlElement(ElementName = "AdamSabtSanadEntezami", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public object AdamSabtSanadEntezami { get; set; }

        [XmlElement(ElementName = "AmDirkard", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmDirkard { get; set; }

        [XmlElement(ElementName = "DateEstehal", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string DateEstehal { get; set; }

        [XmlElement(ElementName = "Estehal", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Estehal { get; set; }

        [XmlElement(ElementName = "MainLName", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string MainLName { get; set; }

        [XmlElement(ElementName = "MainLgId", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string MainLgId { get; set; }
    }

    [XmlRoot(ElementName = "EstelamAsliRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamAsliRowNewResponse : EstelamAsliRowMain
    {

        [XmlElement(ElementName = "AmPeigiri", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmPeigiri { get; set; }

        [XmlElement(ElementName = "EmhalBase", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string EmhalBase { get; set; }

        [XmlElement(ElementName = "EmhalDate", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string EmhalDate { get; set; }

        [XmlElement(ElementName = "EmhalStatus", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string EmhalStatus { get; set; }

        [XmlElement(ElementName = "EmhalType", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string EmhalType { get; set; }

        [XmlElement(ElementName = "GrpType", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string GrpType { get; set; }

        [XmlElement(ElementName = "LastVarizDate", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string LastVarizDate { get; set; }

        [XmlElement(ElementName = "Status", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Status { get; set; }
    }

    public class EstelamAsliRowOldResult
    { 
        
    }
}
