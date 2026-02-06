using Newtonsoft.Json;

namespace Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models.ResponseModels
{
    public class ResponsePersonnelInformation
    {
        /// <summary>
        /// نام و نام خانوادگی
        /// </summary>
        public string EmployeeName { get; set; }

        /// <summary>
        /// نام و نام خانوادگی به انگلیسی
        /// </summary>
        [JsonProperty("EmployeeName_En")]
        public string EnglishEmployeeName { get; set; }

        /// <summary>
        /// شماره همکاری
        /// </summary>
        public long? PersonnelCode { get; set; }

        /// <summary>
        /// آخرین پست همکار
        /// </summary>
        public long? EmployeeWorkPlaceCode { get; set; }

        /// <summary>
        ///  آخرین سمت همکار
        /// </summary>
        public string EmployeeWorkPlaceName { get; set; }

        /// <summary>
        /// محل خدمت
        /// </summary>
        public string JobName { get; set; }

        /// <summary>
        /// شماره موبایل
        /// </summary>
        public string CellPhone { get; set; }

        /// <summary>
        /// پست الکترونیک
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// وضعیت همکاری (شاغل - بازنشسته - معلق - کارآموزش - قطع همکاری)
        /// </summary>
        public string WorkingStatus { get; set; }

        /// <summary>
        /// جنسیت
        /// </summary>
        public string GenderType { get; set; }

        /// <summary>
        /// شغل
        /// </summary>
        [JsonProperty("ShoghlTitle")]
        public string JobTitle { get; set; }
    }
}
