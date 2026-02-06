using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetTaxData.Models.SubModels
{
    public class DataInput
    {
        /// <summary>
        /// شماره/شناسه ملی
        /// </summary>
        [JsonProperty("nationalcode")]
        public string NationalCode { get; set; }

        /// <summary>
        /// تاریخ مؤثر
        /// </summary>
        [JsonProperty("accountingDate")]
        public string AccountingDate { get; set; }

        /// <summary>
        /// سال داده های مالیاتی
        /// </summary>
        [JsonProperty("year")]
        public int? Year { get; set; }

        /// <summary>
        /// درآمد ابرازی عملکرد
        /// </summary>
        [JsonProperty("daramadEbrazi")]
        public long? DaramadEbrazi { get; set; }

        /// <summary>
        /// مالیات ابرازی عملکرد
        /// </summary>
        [JsonProperty("maliatEbrazi")]
        public long? MaliatEbrazi { get; set; }

        /// <summary>
        /// مالیات تشخیصی عملکرد
        /// </summary>
        [JsonProperty("maliatTashkhisi")]
        public long? MaliatTashkhisi { get; set; }

        /// <summary>
        /// مالیات قطعی عملکرد
        /// </summary>
        [JsonProperty("maliatGhati")]
        public long? MaliatGhati { get; set; }

        /// <summary>
        /// مالیات وصولی عملکرد 
        /// </summary>
        [JsonProperty("maliatVosoli")]
        public long? MaliatVosoli { get; set; }

        /// <summary>
        /// جرایم عملکرد
        /// </summary>
        [JsonProperty("jarayem")]
        public long? Jarayem { get; set; }

        /// <summary>
        ///  مانده بدهی مالیات عملکرد
        /// </summary>
        [JsonProperty("bedehiMaliatAmalkard")]
        public long? BedehiMaliatAmalkard { get; set; }

        /// <summary>
        ///  مانده بدهی جریمه عملکرد
        /// </summary>
        [JsonProperty("bedehiJarimehAmalkard")]
        public long? BedehiJarimehAmalkard { get; set; }

        /// <summary>
        /// مالیات حقوق پرداختی کارمندان
        /// </summary>
        [JsonProperty("maliateHoghoghiPardakhtiKarmand")]
        public long? MaliateHoghoghiPardakhtiKarmand { get; set; }

        /// <summary>
        /// مالیات حقوق پرداختی کارفرما 
        /// </summary>
        [JsonProperty("maliateHoghoghiPardakhtiKarfarma")]
        public long? MaliateHoghoghiPardakhtiKarfarma { get; set; }

        /// <summary>
        ///  نوع و تاریخ مالیات پرداختی
        /// </summary>
        [JsonProperty("isMaliatghatiTypeAndDate")]
        public bool? IsMaliatghatiTypeAndDate { get; set; }

        /// <summary>
        ///  نوع و تاریخ مالیات قطعی
        /// </summary>         
        [JsonProperty("isMaliatPardakhtiTypeAndDate")]
        public bool? IsMaliatPardakhtiTypeAndDate { get; set; }

        /// <summary>
        ///  در موعد
        /// </summary>        
        [JsonProperty("darMoed")]
        public bool? DarMoed { get; set; }

        /// <summary>
        /// اطلاعات وصول/اجرا
        /// </summary>         
        [JsonProperty("etelateVosoloEjra")]
        public bool? EtelateVosoloEjra { get; set; }
    }

    public class DataOutput
    {                     
        public string NationalCode { get; set; }
               
        public string AccountingDate { get; set; }
        
        public int? Year { get; set; }
        
        public long? DaramadEbrazi { get; set; }
        
        public long? MaliatEbrazi { get; set; }
        
        public long? MaliatTashkhisi { get; set; }
        
        public long? MaliatGhati { get; set; }
        
        public long? MaliatVosoli { get; set; }
        
        public long? Jarayem { get; set; }
        
        public long? BedehiMaliatAmalkard { get; set; }
        
        public long? BedehiJarimehAmalkard { get; set; }
        
        public long? MaliateHoghoghiPardakhtiKarmand { get; set; }
        
        public long? MaliateHoghoghiPardakhtiKarfarma { get; set; }
        
        public bool? IsMaliatghatiTypeAndDate { get; set; }
        
        public bool? IsMaliatPardakhtiTypeAndDate { get; set; }
        
        public bool? DarMoed { get; set; }
        
        public bool? EtelateVosoloEjra { get; set; }

        public static DataOutput Create(DataInput response)
        {
            if (response == null) return null;

            return new DataOutput
            {
                AccountingDate = response.AccountingDate,
                BedehiJarimehAmalkard = response.BedehiJarimehAmalkard,
                BedehiMaliatAmalkard = response.BedehiMaliatAmalkard,
                DaramadEbrazi = response.DaramadEbrazi,
                DarMoed = response.DarMoed,
                EtelateVosoloEjra = response.EtelateVosoloEjra,
                IsMaliatghatiTypeAndDate = response.IsMaliatghatiTypeAndDate,
                IsMaliatPardakhtiTypeAndDate = response.IsMaliatPardakhtiTypeAndDate,
                Jarayem = response.Jarayem,
                MaliatEbrazi = response.MaliatEbrazi,
                MaliateHoghoghiPardakhtiKarfarma = response.MaliateHoghoghiPardakhtiKarfarma,
                MaliateHoghoghiPardakhtiKarmand = response.MaliateHoghoghiPardakhtiKarmand,
                MaliatGhati = response.MaliatGhati,
                MaliatTashkhisi = response.MaliatTashkhisi,
                MaliatVosoli = response.MaliatVosoli,
                NationalCode = response.NationalCode,
                Year = response.Year
            };
        }
    }
}
