using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InsertVosoli.Models
{
    public class InputRequest
    {
        /// <summary>
        ///كد بانكها مطابق تعريف بانك مركزي
        /// </summary>
        [JsonProperty("p_bank")]
        public string Bank { get; set; }

        /// <summary>
        ///تاريخ پرداخت قبض
        /// </summary>
        [JsonProperty("p_pay_date")]
        public string PayDate { get; set; }

        /// <summary>
        ///شناسه قبض
        /// </summary>
        [JsonProperty("p_bill_id")]
        public string BillId { get; set; }

        /// <summary>
        ///شناسه پرداخت
        /// </summary>
        [JsonProperty("p_payment_id")]
        public string PaymentId { get; set; }

        /// <summary>
        ///شماره پیگیری
        /// </summary>
        [JsonProperty("p_ref_code")]
        public string RefCode { get; set; }

        /// <summary>
        ///کد شعبه عامل دریافت کننده قبض
        /// </summary>
        [JsonProperty("p_branch")]
        public string Branch { get; set; }

        /// <summary>
        ///روش پرداخت
        /// </summary>
        [JsonProperty("p_channel_type")]
        public string ChannelType { get; set; }

        /// <summary>
        ///تاريخ ارسال اطلاعات توسط بانک
        /// </summary>
        [JsonProperty("p_send_date")]
        public string SendDate { get; set; }
    }
}