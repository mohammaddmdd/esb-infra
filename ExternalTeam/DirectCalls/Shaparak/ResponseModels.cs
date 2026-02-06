using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Shaparak
{
    public class ResponseOtp
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("registrationDate")]
        public long? RegistrationDate { get; set; }

        [JsonProperty("deliveryChannels")]
        public DeliveryChannelResponse[] DeliveryChannels { get; set; }

        [JsonProperty("errors")]
        public Error[] Errors { get; set; }
    }

    public class DeliveryChannelResponse
    {
        [Description("دادههای اضافی کانال")]
        [JsonProperty("channelAdditionalData")]
        public string ChannelAdditionalData { get; set; }

        [Description("نوع کانال")]
        [JsonProperty("channelType")]
        public int? ChannelType { get; set; }
    }

    public class ResponseCardInfo
    {
        [JsonProperty("trackingNumber")]
        public string TrackingNumber { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("registrationDate")]
        public string RegistrationDate { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("stan")]
        public string Stan { get; set; }

        [JsonProperty("rrn")]
        public string Rrn { get; set; }

        [JsonProperty("additionalResponseData")]
        public string AdditionalResponseData { get; set; }

        [JsonProperty("cardHolderName")]
        public string CardHolderName { get; set; }

        [JsonProperty("approvalCode")]
        public string ApprovalCode { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("securityFactor")]
        public string SecurityFactor { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("errors")]
        public List<Error> Errors { get; set; }
    }

    public class Error
    {
        [Description("کد خطا")]
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }

        [Description("شرح خطا")]
        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [Description("نام فیلد/ هویت")]
        [JsonProperty("referenceName")]
        public string ReferenceName { get; set; }

        [Description("مقدار منجر به خطا")]
        [JsonProperty("originalValue")]
        public string OriginalValue { get; set; }

        [Description("اطلاعات اضافی")]
        [JsonProperty("extraData")]
        public string ExtraData { get; set; }
    }
}
