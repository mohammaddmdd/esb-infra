using Mediator.Ex.Samat.GetEstelamAsli.Extensions;

namespace Mediator.Ex.Samat.GetEstelamAsli.Models.SubModels
{
    public abstract class BasePureResultEstelamAsli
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

    public class PureResultEstelamAsli : BasePureResultEstelamAsli
    {
        public string AdamSabtSanadEntezami { get; set; }

        public static PureResultEstelamAsli Set(EstelamAsliRowResponse estelamAsliRowResponse)
        {
            if (estelamAsliRowResponse is null)
                return null;

            return new PureResultEstelamAsli()
            {
                AmBedehiKol = estelamAsliRowResponse.AmBedehiKol?.ToNull(),
                AmBenefit = estelamAsliRowResponse.AmBenefit?.ToNull(),
                AmDirkard = estelamAsliRowResponse.AmDirkard?.ToNull(),
                AmEltezam = estelamAsliRowResponse.AmEltezam?.ToNull(),
                AmMashkuk = estelamAsliRowResponse.AmMashkuk?.ToNull(),
                AmMoavagh = estelamAsliRowResponse.AmMoavagh?.ToNull(),
                AmOriginal = estelamAsliRowResponse.AmOriginal?.ToNull(),
                AmSarResid = estelamAsliRowResponse.AmSarResid?.ToNull(),
                AmSukht = estelamAsliRowResponse.AmSukht?.ToNull(),
                AmTahod = estelamAsliRowResponse.AmTahod?.ToNull(),
                ArzCode = estelamAsliRowResponse.ArzCode?.ToNull(),
                BankCode = estelamAsliRowResponse.BankCode?.ToNull(),
                DasteBandi = estelamAsliRowResponse.DasteBandi?.ToNull(),
                Date = estelamAsliRowResponse.Date?.ToNull(),
                DateEstehal = estelamAsliRowResponse.DateEstehal?.ToNull(),
                DateSarResid = estelamAsliRowResponse.DateSarResid?.ToNull(),
                Estehal = estelamAsliRowResponse.Estehal?.ToNull(),
                HadafAzDaryaft = estelamAsliRowResponse.HadafAzDaryaft?.ToNull(),
                MainIdNo = estelamAsliRowResponse.MainIdNo?.ToNull(),
                MainLgId = estelamAsliRowResponse.MainLgId?.ToNull(),
                MainLName = estelamAsliRowResponse.MainLName?.ToNull(),
                MainName = estelamAsliRowResponse.MainName?.ToNull(),
                PlaceCdMasraf = estelamAsliRowResponse.PlaceCdMasraf?.ToNull(),
                RequestNum = estelamAsliRowResponse.RequestNum?.ToNull(),
                RequstType = estelamAsliRowResponse.RequstType?.ToNull(),
                RsrcTamin = estelamAsliRowResponse.RsrcTamin?.ToNull(),
                ShobeCode = estelamAsliRowResponse.ShobeCode?.ToNull(),
                ShobeName = estelamAsliRowResponse.ShobeName?.ToNull(),
                Type = estelamAsliRowResponse.Type?.ToNull(),
                AdamSabtSanadEntezami = estelamAsliRowResponse.AdamSabtSanadEntezami?.ToNull(),
            };
        }
    }

    public class NewPureResultEstelamAsli : BasePureResultEstelamAsli
    {
        public string AmPeigiri { get; set; }

        public string EmhalBase { get; set; }

        public string EmhalType { get; set; }

        public string EmhalStatus { get; set; }

        public string EmhalDate { get; set; }

        public string GrpType { get; set; }

        public string LastVarizDate { get; set; }

        public string Status { get; set; }

        public static NewPureResultEstelamAsli Set(EstelamAsliRowResponse estelamAsliRowResponse)
        {
            if (estelamAsliRowResponse is null)
                return null;

            return new NewPureResultEstelamAsli()
            {
                AmBedehiKol = estelamAsliRowResponse.AmBedehiKol?.ToNull(),
                AmBenefit = estelamAsliRowResponse.AmBenefit?.ToNull(),
                AmDirkard = estelamAsliRowResponse.AmDirkard?.ToNull(),
                AmEltezam = estelamAsliRowResponse.AmEltezam?.ToNull(),
                AmMashkuk = estelamAsliRowResponse.AmMashkuk?.ToNull(),
                AmMoavagh = estelamAsliRowResponse.AmMoavagh?.ToNull(),
                AmOriginal = estelamAsliRowResponse.AmOriginal?.ToNull(),
                AmSarResid = estelamAsliRowResponse.AmSarResid?.ToNull(),
                AmSukht = estelamAsliRowResponse.AmSukht?.ToNull(),
                AmTahod = estelamAsliRowResponse.AmTahod?.ToNull(),
                ArzCode = estelamAsliRowResponse.ArzCode?.ToNull(),
                BankCode = estelamAsliRowResponse.BankCode?.ToNull(),
                DasteBandi = estelamAsliRowResponse.DasteBandi?.ToNull(),
                Date = estelamAsliRowResponse.Date?.ToNull(),
                DateEstehal = estelamAsliRowResponse.DateEstehal?.ToNull(),
                DateSarResid = estelamAsliRowResponse.DateSarResid?.ToNull(),
                Estehal = estelamAsliRowResponse.Estehal?.ToNull(),
                HadafAzDaryaft = estelamAsliRowResponse.HadafAzDaryaft?.ToNull(),
                MainIdNo = estelamAsliRowResponse.MainIdNo?.ToNull(),
                MainLgId = estelamAsliRowResponse.MainLgId?.ToNull(),
                MainLName = estelamAsliRowResponse.MainLName?.ToNull(),
                MainName = estelamAsliRowResponse.MainName?.ToNull(),
                PlaceCdMasraf = estelamAsliRowResponse.PlaceCdMasraf?.ToNull(),
                RequestNum = estelamAsliRowResponse.RequestNum?.ToNull(),
                RequstType = estelamAsliRowResponse.RequstType?.ToNull(),
                RsrcTamin = estelamAsliRowResponse.RsrcTamin?.ToNull(),
                ShobeCode = estelamAsliRowResponse.ShobeCode?.ToNull(),
                ShobeName = estelamAsliRowResponse.ShobeName?.ToNull(),
                Type = estelamAsliRowResponse.Type?.ToNull(),
                AmPeigiri = estelamAsliRowResponse?.AmPeigiri?.ToNull(),
                EmhalBase = estelamAsliRowResponse.EmhalBase?.ToNull(),
                EmhalType = estelamAsliRowResponse.EmhalType?.ToNull(),
                EmhalStatus = estelamAsliRowResponse.EmhalStatus?.ToNull(),
                EmhalDate = estelamAsliRowResponse.EmhalDate?.ToNull(),
                GrpType = estelamAsliRowResponse.GrpType?.ToNull(),
                LastVarizDate = estelamAsliRowResponse.LastVarizDate?.ToNull(),
                Status = estelamAsliRowResponse.Status?.ToNull(),                 
            };
        }
    }
}
