using Mediator.Dgt.PodNotinou.InvokeEvent.Helpers;
using Mediator.Dgt.PodNotinou.InvokeEvent.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models.OutputRequestModels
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

        public static OutputRecipientInfos Create(InputRecipientInfos input)
        {
            if (input == null) return null;

            return new OutputRecipientInfos
            {
                EmailInfo = OutputEmailInfo.Create(input.EmailInfo),//OutputEmailInfo.CheckIsNull(input.EmailInfo) ? null : OutputEmailInfo.Create(input.EmailInfo),
                FinalMobileNumber = input.FinalMobileNumber,//CommonHelper.CalcNullObject(input.FinalMobileNumber),
                PrimaryId = input.PrimaryId,//,CommonHelper.CalcNullObject(input.PrimaryId),
                PrimaryIdType = input.PrimaryIdType,//CommonHelper.CalcNullObject(input.PrimaryIdType),
                PushInfo = OutputPushInfo.Create(input.PushInfo),//OutputPushInfo.CheckIsNull(input.PushInfo) ? null : OutputPushInfo.Creae(input.PushInfo),
                SecondaryId = input.SecondaryId,//CommonHelper.CalcNullObject(input.SecondaryId),
                SecondaryIdType = input.SecondaryIdType,//CommonHelper.CalcNullObject(input.SecondaryIdType),
                Variables = input.Variables,//CommonHelper.CalcNullObject(input.Variables)
            };
        }

        //public static bool CheckIsNull(InputRecipientInfos inputRecipientInfos)
        //{
        //    if (inputRecipientInfos == null) return true;
        //
        //    return OutputEmailInfo.CheckIsNull(inputRecipientInfos.EmailInfo) &&
        //            CommonHelper.CheckIsNull(inputRecipientInfos.FinalMobileNumber) &&
        //            CommonHelper.CheckIsNull(inputRecipientInfos.PrimaryId) &&
        //            CommonHelper.CheckIsNull(inputRecipientInfos.PrimaryIdType) &&
        //            OutputPushInfo.CheckIsNull(inputRecipientInfos.PushInfo) &&
        //            CommonHelper.CheckIsNull(inputRecipientInfos.SecondaryId) &&
        //            CommonHelper.CheckIsNull(inputRecipientInfos.SecondaryIdType) &&
        //            CommonHelper.CheckIsNull(inputRecipientInfos.Variables);
        //}
    }
}