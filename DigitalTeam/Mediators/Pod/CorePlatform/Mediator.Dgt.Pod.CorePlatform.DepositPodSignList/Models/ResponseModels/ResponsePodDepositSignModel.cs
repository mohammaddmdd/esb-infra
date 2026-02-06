using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.DepositPodSignList.Models.ResponseModels
{
    public class ResponsePodDepositSign
    {
        /// <summary>
        /// شماره مشتری پاسارگادی
        /// </summary>
        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        /// <summary>
        /// نام صاحب امضا
        /// </summary>
        [JsonProperty("fullName")]
        public string FullName { get; set; }

        [JsonProperty("sign")]
        public string Sign { get; set; }

        [JsonProperty("customerRelationWithDepositPersian")]
        public string CustomerRelationWithDepositPersian { get; set; }

        [JsonProperty("customerRelationWithDepositEnglish")]
        public string CustomerRelationWithDepositEnglish { get; set; }

        [JsonProperty("businessRelationWithDepositSrvList")]
        public List<ResponseBusinessRelationWithDeposit> BusinessRelationWithDepositServerList { get; set; }
    }
}
