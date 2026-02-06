using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.PromissoryInquery.Models.SubModels
{
    public class GuarantorResponse
    {
        /// <summary>
        /// نوع شخص ضامن (حقیقی یا حقوقی)
        /// </summary>
        [JsonProperty("guaranteeType")]
        public string GuaranteeType { get; set; }

        /// <summary>
        /// شماره/شناسه ملی ضامن سفته
        /// </summary>
        [JsonProperty("guaranteeNN")]
        public string GuaranteeNN { get; set; }

        /// <summary>
        /// کد ثنای ضامن سفته
        /// </summary>
        [JsonProperty("guaranteeSanaCode")]
        public string GuaranteeSanaCode { get; set; }

        /// <summary>
        /// شماره همراه ضامن سفته
        /// </summary>
        [JsonProperty("guaranteeCellphone")]
        public long? GuaranteeCellphone { get; set; }

        /// <summary>
        /// نام کامل ضامن سفته
        /// </summary>
        [JsonProperty("guaranteeFullName")]
        public string GuaranteeFullName { get; set; }

        /// <summary>
        /// شماره حساب ضامن سفته
        /// </summary>
        [JsonProperty("guaranteeAccountNumber")]
        public string GuaranteeAccountNumber { get; set; }

        /// <summary>
        /// محل اقامت ضامن سفته
        /// </summary>
        [JsonProperty("guaranteeAddress")]
        public string GuaranteeAddress { get; set; }

        /// <summary>
        /// شماره ملی صادرکننده سفته
        /// </summary>
        [JsonProperty("nationalNumber")]
        public string NationalNumber { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        [JsonProperty("description")]
        public string Description { get; set; }

        /// <summary>
        /// تاریخ صدور سفته
        /// </summary>
        [JsonProperty("creationDate")]
        public string CreationDate { get; set; }

        /// <summary>
        /// زمان صدور ضمانت
        /// </summary>
        [JsonProperty("creationTime")]
        public string CreationTime { get; set; }
    }

    public class GuarantorResult
    {
        public string GuaranteeType { get; set; }

        public string GuaranteeNN { get; set; }

        public string GuaranteeSanaCode { get; set; }

        public long? GuaranteeCellphone { get; set; }

        public string GuaranteeFullName { get; set; }

        public string GuaranteeAccountNumber { get; set; }

        public string GuaranteeAddress { get; set; }

        public string NationalNumber { get; set; }

        public string Description { get; set; }

        public string CreationDate { get; set; }

        public string CreationTime { get; set; }

        public static GuarantorResult Set(GuarantorResponse guarantor)
        {
            if (guarantor == null) return null;

            return new GuarantorResult
            {
                GuaranteeType = guarantor.GuaranteeType,
                GuaranteeNN = guarantor.GuaranteeNN,
                GuaranteeSanaCode = guarantor.GuaranteeSanaCode,
                GuaranteeCellphone = guarantor.GuaranteeCellphone,
                GuaranteeFullName = guarantor.GuaranteeFullName,
                GuaranteeAccountNumber = guarantor.GuaranteeAccountNumber,
                GuaranteeAddress = guarantor.GuaranteeAddress,
                NationalNumber = guarantor.NationalNumber,
                Description = guarantor.Description,
                CreationDate = guarantor.CreationDate,
                CreationTime = guarantor.CreationTime
            };
        }
    }
}
