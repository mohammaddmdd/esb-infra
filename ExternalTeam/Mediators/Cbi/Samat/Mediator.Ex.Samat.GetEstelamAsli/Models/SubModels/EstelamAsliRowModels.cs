using System.Xml.Serialization;
using Mediator.Ex.Samat.GetEstelamAsli.Extensions;

namespace Mediator.Ex.Samat.GetEstelamAsli.Models.SubModels
{
    #region Response

    [XmlRoot(ElementName = "EstelamAsliRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class EstelamAsliRowResponse
    {
        [XmlElement(ElementName = "AdamSabtSanadEntezami", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AdamSabtSanadEntezami { get; set; }

        [XmlElement(ElementName = "AmBedehiKol", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmBedehiKol { get; set; }

        [XmlElement(ElementName = "AmBenefit", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmBenefit { get; set; }

        [XmlElement(ElementName = "AmDirkard", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmDirkard { get; set; }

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

        [XmlElement(ElementName = "DateEstehal", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string DateEstehal { get; set; }

        [XmlElement(ElementName = "DateSarResid", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string DateSarResid { get; set; }

        [XmlElement(ElementName = "Estehal", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Estehal { get; set; }

        [XmlElement(ElementName = "HadafAzDaryaft", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string HadafAzDaryaft { get; set; }

        [XmlElement(ElementName = "MainIdNo", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string MainIdNo { get; set; }

        [XmlElement(ElementName = "MainLName", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string MainLName { get; set; }

        [XmlElement(ElementName = "MainLgId", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string MainLgId { get; set; }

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

        [XmlElement(ElementName = "AmPeigiri", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string AmPeigiri { get; set; }

        [XmlElement(ElementName = "EmhalBase", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string EmhalBase { get; set; }

        [XmlElement(ElementName = "EmhalType", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string EmhalType { get; set; }

        [XmlElement(ElementName = "EmhalStatus", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string EmhalStatus { get; set; }

        [XmlElement(ElementName = "EmhalDate", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string EmhalDate { get; set; }

        [XmlElement(ElementName = "GrpType", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string GrpType { get; set; }

        [XmlElement(ElementName = "LastVarizDate", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string LastVarizDate { get; set; }

        [XmlElement(ElementName = "Status", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string Status { get; set; }
    }
    #endregion

    #region Result
    public abstract class BaseResultEstelamAsli
    {
        public string AmBedehiKol { get; set; }

        public string AmBenefit { get; set; }

        public string AmDirkard { get; set; }

        public string AmEltezam { get; set; }

        public string AmMashkuk { get; set; }

        public string AmMoavagh { get; set; }

        public string AmOriginal { get; set; }

        public string AmSarResid { get; set; }

        public string AmSukht { get; set; }

        public string AmTahod { get; set; }

        public string ArzCode { get; set; }

        public string BankCode { get; set; }

        public string DasteBandi { get; set; }

        public string Date { get; set; }

        public string DateEstehal { get; set; }

        public string DateSarResid { get; set; }

        public string Estehal { get; set; }

        public string HadafAzDaryaft { get; set; }

        public string MainIdNo { get; set; }

        public string MainLName { get; set; }

        public string MainLgId { get; set; }

        public string MainName { get; set; }

        public string PlaceCdMasraf { get; set; }

        public string RequestNum { get; set; }

        public string RequstType { get; set; }

        public string RsrcTamin { get; set; }

        public string ShobeCode { get; set; }

        public string ShobeName { get; set; }

        public string Type { get; set; }
        
    }

    public class ResultEstelamAsli : BaseResultEstelamAsli
    {
        public string AdamSabtSanadEntezami { get; set; }

        public static ResultEstelamAsli Set(EstelamAsliRowResponse estelamAsliRowResponse)
        {
            if (estelamAsliRowResponse is null)
                return null;

            return new ResultEstelamAsli()
            {
                AdamSabtSanadEntezami = estelamAsliRowResponse.AdamSabtSanadEntezami?.ToNull(),
                HadafAzDaryaft = estelamAsliRowResponse.HadafAzDaryaft?.ToNull(),
                PlaceCdMasraf = estelamAsliRowResponse.PlaceCdMasraf?.ToNull(),
                DateSarResid = estelamAsliRowResponse.DateSarResid?.ToNull(),
                AmBedehiKol = estelamAsliRowResponse.AmBedehiKol?.ToNull(),
                DateEstehal = estelamAsliRowResponse.DateEstehal?.ToNull(),
                AmSarResid = estelamAsliRowResponse.AmSarResid?.ToNull(),
                AmOriginal = estelamAsliRowResponse.AmOriginal?.ToNull(),
                DasteBandi = estelamAsliRowResponse.DasteBandi?.ToNull(),
                RequestNum = estelamAsliRowResponse.RequestNum?.ToNull(),
                RequstType = estelamAsliRowResponse.RequstType?.ToNull(),
                AmBenefit = estelamAsliRowResponse.AmBenefit?.ToNull(),
                AmDirkard = estelamAsliRowResponse.AmDirkard?.ToNull(),
                AmEltezam = estelamAsliRowResponse.AmEltezam?.ToNull(),
                AmMashkuk = estelamAsliRowResponse.AmMashkuk?.ToNull(),
                AmMoavagh = estelamAsliRowResponse.AmMoavagh?.ToNull(),
                ShobeName = estelamAsliRowResponse.ShobeName?.ToNull(),
                MainLName = estelamAsliRowResponse.MainLName?.ToNull(),
                ShobeCode = estelamAsliRowResponse.ShobeCode?.ToNull(),
                RsrcTamin = estelamAsliRowResponse.RsrcTamin?.ToNull(),
                BankCode = estelamAsliRowResponse.BankCode?.ToNull(),
                MainIdNo = estelamAsliRowResponse.MainIdNo?.ToNull(),
                MainLgId = estelamAsliRowResponse.MainLgId?.ToNull(),
                MainName = estelamAsliRowResponse.MainName?.ToNull(),
                AmSukht = estelamAsliRowResponse.AmSukht?.ToNull(),
                AmTahod = estelamAsliRowResponse.AmTahod?.ToNull(),
                ArzCode = estelamAsliRowResponse.ArzCode?.ToNull(),
                Estehal = estelamAsliRowResponse.Estehal?.ToNull(),
                Date = estelamAsliRowResponse.Date?.ToNull(),
                Type = estelamAsliRowResponse.Type?.ToNull()
            };
        }
    }

    public class NewResultEstelamAsli : BaseResultEstelamAsli
    {
        public string AmPeigiri { get; set; }

        public string EmhalBase { get; set; }

        public string EmhalType { get; set; }

        public string EmhalStatus { get; set; }

        public string EmhalDate { get; set; }

        public string GrpType { get; set; }

        public string LastVarizDate { get; set; }

        public string Status { get; set; }

        public static NewResultEstelamAsli Set(EstelamAsliRowResponse estelamAsliRowResponse)
        {
            if (estelamAsliRowResponse is null)
                return null;

            return new NewResultEstelamAsli()
            {
                HadafAzDaryaft = estelamAsliRowResponse.HadafAzDaryaft?.ToNull(),
                PlaceCdMasraf = estelamAsliRowResponse.PlaceCdMasraf?.ToNull(),
                LastVarizDate = estelamAsliRowResponse.LastVarizDate?.ToNull(), 
                DateSarResid = estelamAsliRowResponse.DateSarResid?.ToNull(),
                AmBedehiKol = estelamAsliRowResponse.AmBedehiKol?.ToNull(),
                DateEstehal = estelamAsliRowResponse.DateEstehal?.ToNull(),
                EmhalStatus = estelamAsliRowResponse.EmhalStatus?.ToNull(), 
                AmOriginal = estelamAsliRowResponse.AmOriginal?.ToNull(),
                DasteBandi = estelamAsliRowResponse.DasteBandi?.ToNull(),
                AmSarResid = estelamAsliRowResponse.AmSarResid?.ToNull(),
                RequestNum = estelamAsliRowResponse.RequestNum?.ToNull(),
                RequstType = estelamAsliRowResponse.RequstType?.ToNull(),
                AmBenefit = estelamAsliRowResponse.AmBenefit?.ToNull(),
                AmDirkard = estelamAsliRowResponse.AmDirkard?.ToNull(),
                AmEltezam = estelamAsliRowResponse.AmEltezam?.ToNull(),
                AmMashkuk = estelamAsliRowResponse.AmMashkuk?.ToNull(),
                AmMoavagh = estelamAsliRowResponse.AmMoavagh?.ToNull(),
                MainLName = estelamAsliRowResponse.MainLName?.ToNull(),
                EmhalType = estelamAsliRowResponse.EmhalType?.ToNull(), 
                RsrcTamin = estelamAsliRowResponse.RsrcTamin?.ToNull(),
                ShobeCode = estelamAsliRowResponse.ShobeCode?.ToNull(),
                ShobeName = estelamAsliRowResponse.ShobeName?.ToNull(),
                AmPeigiri = estelamAsliRowResponse?.AmPeigiri?.ToNull(), 
                EmhalBase = estelamAsliRowResponse.EmhalBase?.ToNull(), 
                EmhalDate = estelamAsliRowResponse.EmhalDate?.ToNull(), 
                MainName = estelamAsliRowResponse.MainName?.ToNull(),
                BankCode = estelamAsliRowResponse.BankCode?.ToNull(),
                MainLgId = estelamAsliRowResponse.MainLgId?.ToNull(),
                MainIdNo = estelamAsliRowResponse.MainIdNo?.ToNull(),
                ArzCode = estelamAsliRowResponse.ArzCode?.ToNull(),
                Estehal = estelamAsliRowResponse.Estehal?.ToNull(),
                AmSukht = estelamAsliRowResponse.AmSukht?.ToNull(),
                AmTahod = estelamAsliRowResponse.AmTahod?.ToNull(),
                GrpType = estelamAsliRowResponse.GrpType?.ToNull(), 
                Status = estelamAsliRowResponse.Status?.ToNull(), 
                Type = estelamAsliRowResponse.Type?.ToNull(),
                Date = estelamAsliRowResponse.Date?.ToNull(),
            };
        }
    }

    #endregion
}
