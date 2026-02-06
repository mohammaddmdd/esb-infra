using Mediator.Ex.Pod.EventsFire.Helpers;
using Mediator.Ex.Pod.EventsFire.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.EventsFire.Models.OutputRequestModels
{
    public class OutputRecipientInfos
    {
        [JsonProperty("emailInfo")]
        public OutputEmailInfo EmailInfo { get; set; }

        [JsonProperty("finalMobileNumber")]
        public string FinalMobileNumber { get; set; }

        [JsonProperty("primaryId")]
        public string PrimaryId { get; set; }

        [JsonProperty("primaryIdType")]
        public string PrimaryIdType { get; set; }

        [JsonProperty("pushInfo")]
        public OutputPushInfo PushInfo { get; set; }

        [JsonProperty("secondaryId")]
        public string SecondaryId { get; set; }

        [JsonProperty("secondaryIdType")]
        public string SecondaryIdType { get; set; }

        [JsonProperty("variables")]
        public Dictionary<string, string> Variables { get; set; }

        public static OutputRecipientInfos Create(InputRecipientInfos data)
        {
            if (data == null) return null;

            return new OutputRecipientInfos
            {
                EmailInfo = OutputEmailInfo.Create(data.EmailInfo),//OutputEmailInfo.CheckIsNull(data.EmailInfo) ? null : OutputEmailInfo.Set(data.EmailInfo),
                FinalMobileNumber = data.FinalMobileNumber,//CommonHelper.CalcNullObject(data.FinalMobileNumber),
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                PushInfo = OutputPushInfo.Create(data.PushInfo),//OutputPushInfo.CheckIsNull(data.PushInfo) ? null : OutputPushInfo.Set(data.PushInfo),
                SecondaryId = data.SecondaryId,//CommonHelper.CalcNullObject(data.SecondaryId),
                SecondaryIdType = data.SecondaryIdType,//CommonHelper.CalcNullObject(data.SecondaryIdType),
                Variables = data.Variables,//CommonHelper.CalcNullObject(data.Variables)
            };
        }
    }
}
