namespace Mediator.Ex.Samat.GetEstelamRqNo.Models.SubModels
{
    public class NewEstelamAsliRowResult
    {
        public string AmBedehiKol { get; set; }

        public string AmBenefit { get; set; }

        public string AmEltezam { get; set; }

        public string AmMashkuk { get; set; }

        public string AmMoavagh { get; set; }

        public string AmOriginal { get; set; }

        public string AmPeigiri { get; set; }

        public string AmSarResid { get; set; }

        public string AmSukht { get; set; }

        public string AmTahod { get; set; }

        public string ArzCode { get; set; }

        public string BankCode { get; set; }

        public string DasteBandi { get; set; }

        public string Date { get; set; }

        public string DateSarResid { get; set; }

        public string EmhalBase { get; set; }

        public string EmhalDate { get; set; }

        public string EmhalStatus { get; set; }

        public string EmhalType { get; set; }

        public string GrpType { get; set; }

        public string HadafAzDaryaft { get; set; }

        public string LastVarizDate { get; set; }

        public string MainIdNo { get; set; }

        public string MainName { get; set; }

        public string PlaceCdMasraf { get; set; }

        public string RequestNum { get; set; }

        public string RequstType { get; set; }

        public string RsrcTamin { get; set; }

        public string ShobeCode { get; set; }

        public string ShobeName { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }

        public static NewEstelamAsliRowResult Set(EstelamAsliRowNewResponse response)
        {
            if (response is null)
                return null;

            return new NewEstelamAsliRowResult
            {
                AmBedehiKol = response.AmBedehiKol,
                AmBenefit = response.AmBenefit,
                AmEltezam = response.AmEltezam,
                AmMashkuk = response.AmMashkuk,
                AmMoavagh = response.AmMoavagh,
                AmOriginal = response.AmOriginal,
                AmPeigiri = response.AmPeigiri,
                AmSarResid = response.AmSarResid,
                AmSukht = response.AmSukht,
                AmTahod = response.AmTahod,
                ArzCode = response.ArzCode,
                BankCode = response.BankCode,
                DasteBandi = response.DasteBandi,
                Date = response.Date,
                DateSarResid = response.DateSarResid,
                EmhalBase = response.EmhalBase,
                EmhalDate = response.EmhalDate,
                EmhalStatus = response.EmhalStatus,
                EmhalType = response.EmhalType,
                GrpType = response.GrpType,
                HadafAzDaryaft = response.HadafAzDaryaft,
                LastVarizDate = response.LastVarizDate,
                MainIdNo = response.MainIdNo,
                MainName = response.MainName,
                PlaceCdMasraf = response.PlaceCdMasraf,
                RequestNum = response.RequestNum,
                RequstType = response.RequstType,
                RsrcTamin = response.RsrcTamin,
                ShobeCode = response.ShobeCode,
                ShobeName = response.ShobeName,
                Status = response.Status,
                Type = response.Type                
            };
        }
    }
    
    public class OldEstelamAsliRowResult
    {
        public string AmBedehiKol { get; set; }

        public string AmBenefit { get; set; }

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

        public string DateSarResid { get; set; }

        public string HadafAzDaryaft { get; set; }

        public string MainIdNo { get; set; }

        public string MainName { get; set; }

        public string PlaceCdMasraf { get; set; }

        public string RequestNum { get; set; }

        public string RequstType { get; set; }

        public string RsrcTamin { get; set; }

        public string ShobeCode { get; set; }

        public string ShobeName { get; set; }

        public string Type { get; set; }

        public object AdamSabtSanadEntezami { get; set; }

        public string AmDirkard { get; set; }

        public string DateEstehal { get; set; }

        public string Estehal { get; set; }

        public string MainLName { get; set; }

        public string MainLgId { get; set; }

        public static OldEstelamAsliRowResult Set(EstelamAsliRowOldResponse response)
        {
            if (response is null)
                return null;

            return new OldEstelamAsliRowResult
            {
                AmBedehiKol = response.AmBedehiKol,
                AmBenefit = response.AmBenefit,
                AmEltezam = response.AmEltezam,
                AmMashkuk = response.AmMashkuk,
                AmMoavagh = response.AmMoavagh,
                AmOriginal = response.AmOriginal,
                AmSarResid = response.AmSarResid,
                AmSukht = response.AmSukht,
                AmTahod = response.AmTahod,
                ArzCode = response.ArzCode,
                BankCode = response.BankCode,
                DasteBandi = response.DasteBandi,
                Date = response.Date,
                DateSarResid = response.DateSarResid,
                HadafAzDaryaft = response.HadafAzDaryaft,
                MainIdNo = response.MainIdNo,
                MainName = response.MainName,
                PlaceCdMasraf = response.PlaceCdMasraf,
                RequestNum = response.RequestNum,
                RequstType = response.RequstType,
                RsrcTamin = response.RsrcTamin,
                ShobeCode = response.ShobeCode,
                ShobeName = response.ShobeName,
                Type = response.Type,
                AdamSabtSanadEntezami = response.AdamSabtSanadEntezami,
                AmDirkard = response.AmDirkard,
                DateEstehal = response.DateEstehal,
                Estehal = response.Estehal,
                MainLgId = response.MainLgId,
                MainLName = response.MainLName                
            };
        }
    }    
}
