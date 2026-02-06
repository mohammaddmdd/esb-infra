
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;

namespace Mediator.In.Insurance.EstelamBadaneh.Models
{

    public class ResponseModel
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public string HasError { get; set; }

        [JsonProperty("validations")]
        public List<Validation> Validations { get; set; }
        
        [JsonProperty("haghBimehList")]
        public List<HaghBimeh> HaghBimehList { get; set; }

    }

   public class HaghBimeh
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }
       
        [JsonProperty("validations")]
        public string[] Validations { get; set; }

        [JsonProperty("parameter")]
        public Parameter parameter { get; set; }

        [JsonProperty("haghbimehKhales")]
        public string HaghbimehKhales { get; set; }

        [JsonProperty("maaliat")]
        public string Maaliat { get; set; }

        [JsonProperty("avarez")]
        public string Avarez { get; set; }
       
        [JsonProperty("haghbimeh")]
        public string Haghbimeh { get; set; }

        [JsonProperty("vahedPooli")]
        public string VahedPooli { get; set; }

        [JsonProperty("haghBimehDetailList")]
        public string[] HaghBimehDetailList { get; set; }

        [JsonProperty("tarhSodoorIDList")]
        public int[] TarhSodoorIDList { get; set; }

    }

    public class Validation
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("errMsgKey")]
        public string ErrMsgKey { get; set; }

        [JsonProperty("parameters")]
        public string[] Parameters { get; set; }

        [JsonProperty("warning")]
        public bool Warning { get; set; }
    }

    public class Parameter
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }

        [JsonProperty("validations")]
        public string[] Validations { get; set; }

        [JsonProperty("noeSystem")]
        public string NoeSystem { get; set; }

        private string startDate;
        [JsonProperty("tarikhShoroo")]
        public string TarikhShoroo
        {
            get { return startDate; }
            set { startDate = string.IsNullOrEmpty(value) ? null : TimeStampConvertor.UnixTimeStampToDateTime(value); }
        }
        
        private string endDate;
        [JsonProperty("tarikhPayan")]
        public string TarikhPayan
        {
            get { return endDate; }
            set { endDate = string.IsNullOrEmpty(value) ? null : TimeStampConvertor.UnixTimeStampToDateTime(value); }
        }

        [JsonProperty("noeBimehID")]
        public string NoeBimehID { get; set; }
        
        [JsonProperty("movafeghatNamehID")]
        public string MovafeghatNamehID { get; set; }

        [JsonProperty("tarhSodoorIDList")]
        public int[] TarhSodoorIDList { get; set; }

        [JsonProperty("tipID")]
        public string TipID { get; set; }

        [JsonProperty("moredEstefadehID")]
        public string MoredEstefadehID { get; set; }

        [JsonProperty("otaghBarID")]
        public string OtaghBarID { get; set; }

        [JsonProperty("noePelakID")]
        public string NoePelakID { get; set; }

        [JsonProperty("saleSakht")]
        public string SaleSakht { get; set; }

        [JsonProperty("taghvimSaleSakht")]
        public string TaghvimSaleSakht { get; set; }

        [JsonProperty("sefrKiloometr")]
        public string SefrKiloometr { get; set; }

        private string buyDate;
        [JsonProperty("tarikhKharidKhodro")]
        public string TarikhKharidKhodro
        {
            get { return buyDate; }
            set { buyDate = string.IsNullOrEmpty(value) ? null : TimeStampConvertor.UnixTimeStampToDateTime(value); }
        }

        private string recieveDate;
        [JsonProperty("tarikhTahvilKhodro")]
        public string TarikhTahvilKhodro
        {
            get { return recieveDate; }
            set { recieveDate = string.IsNullOrEmpty(value) ? null : TimeStampConvertor.UnixTimeStampToDateTime(value); }
        }

        [JsonProperty("arzeshVasileh")]
        public string ArzeshVasileh { get; set; }

        [JsonProperty("arzeshYadak")]
        public string ArzeshYadak { get; set; }

        [JsonProperty("feranshizID")]
        public string FeranshizID { get; set; }

        [JsonProperty("takhfifAdamKhesID")]
        public string TakhfifAdamKhesID { get; set; }

        [JsonProperty("poosheshAsliID")]
        public string PoosheshAsliID { get; set; }

        [JsonProperty("vasilehEzafiList")]
        public List<ExtraTools> VasilehEzafiList { get; set; }
        
        [JsonProperty("poosheshTakmiliList")]
        public List<PoosheshTakmili> PoosheshTakmiliList { get; set; }
        
        [JsonProperty("template")]
        public bool Template { get; set; }
    }

    public class ExtraTools
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }

        [JsonProperty("validations")]
        public string[] Validations { get; set; }

        [JsonProperty("vasilehID")]
        public string VasilehID { get; set; }

        [JsonProperty("arzesh")]
        public string Arzesh { get; set; }

        [JsonProperty("isFabric")]
        public string IsFabric { get; set; }
    }

    public class PoosheshTakmili
    {
        [JsonProperty("success")]
        public bool Success { get; set; }

        [JsonProperty("hasError")]
        public bool HasError { get; set; }

        [JsonProperty("validations")]
        public string[] Validations { get; set; }

        [JsonProperty("poosheshID")]
        public string PoosheshID { get; set; }

        [JsonProperty("mashmoolTakhfif")]
        public string MashmoolTakhfif { get; set; }

        [JsonProperty("takhfifAdamKhesID")]
        public string TakhfifAdamKhesID { get; set; }

    }

    public class TimeStampConvertor
    {
        public static string UnixTimeStampToDateTime(string unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddMilliseconds(long.Parse(unixTimeStamp)).ToLocalTime();
            return dateTime.Date.GetShamsiDateString().AddSlashToDateString() + " " + dateTime.ToString("hh:mm:ss.fff");
        }
    }
}
