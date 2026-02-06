using Mediator.Ex.Pod.EventsFire.Helpers;
using Mediator.Ex.Pod.EventsFire.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.EventsFire.Models.OutputRequestModels
{
    public class OutputEmailInfo
    {
        [JsonProperty("bcc")]
        public List<string> Bcc { get; set; }

        [JsonProperty("cc")]
        public List<string> Cc { get; set; }

        [JsonProperty("configId")]
        public string ConfigId { get; set; }

        [JsonProperty("fileHashes")]
        public List<string> FileHashes { get; set; }

        [JsonProperty("plainText")]
        public string PlainText { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        //public static bool CheckIsNull(InputEmailInfo emailInfo)
        //{
        //    if (emailInfo == null) return true;
        //
        //    return CommonHelper.CheckIsNull(emailInfo.Bcc) &&
        //            CommonHelper.CheckIsNull(emailInfo.Cc) &&
        //            CommonHelper.CheckIsNull(emailInfo.ConfigId) &&
        //            CommonHelper.CheckIsNull(emailInfo.FileHashes) &&
        //            CommonHelper.CheckIsNull(emailInfo.PlainText) &&
        //            CommonHelper.CheckIsNull(emailInfo.Subject);
        //}

        public static OutputEmailInfo Create(InputEmailInfo input)
        {
            if (input == null) return null;

            return new OutputEmailInfo
            {
                Bcc = input.Bcc,//CommonHelper.CalcNullObject(input.Bcc),
                Cc = input.Cc,//CommonHelper.CalcNullObject(input.Cc),
                ConfigId = input.ConfigId,//CommonHelper.CalcNullObject(input.ConfigId),
                FileHashes = input.FileHashes,//CommonHelper.CalcNullObject(input.FileHashes),
                PlainText = input.PlainText,//CommonHelper.CalcNullObject(input.PlainText),
                Subject = input.Subject,//CommonHelper.CalcNullObject(input.Subject)
            };
        }
    }
}
