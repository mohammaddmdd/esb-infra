using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models.ResponseModels
{
    public class ResponseDepositPodSignList
    {
        /// <summary>
        /// نام صاحب حساب
        /// </summary>
        [JsonProperty("firstName")]
        public string FirstName { get; set; }

        /// <summary>
        /// نام‌خانوادگی صاحب حساب
        /// </summary>
        [JsonProperty("lastName")]
        public string LastName { get; set; }

        /// <summary>
        /// وضعیت حساب
        /// </summary>
        [JsonProperty("newAccountState")]
        public string NewAccountState { get; set; }

        /// <summary>
        /// شناسه کاربری صاحب حساب
        /// </summary>
        [JsonProperty("userId")]
        public long? UserId { get; set; }

        /// <summary>
        /// شماره شبای حساب
        /// </summary>
        [JsonProperty("sheba")]
        public string Sheba { get; set; }

        /// <summary>
        /// شماره سپرده حساب
        /// </summary>
        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        /// <summary>
        /// نام حساب
        /// </summary>
        [JsonProperty("depositNumberName")]
        public string DepositNumberName { get; set; }

        /// <summary>
        /// مبلغ برداشت از حساب
        /// </summary>
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        /// <summary>
        /// تاریخ درخواست برداشت
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("podDepositSignSrvList")]
        public List<ResponsePodDepositSign> PodDepositSignServerList { get; set; }
    }
}
