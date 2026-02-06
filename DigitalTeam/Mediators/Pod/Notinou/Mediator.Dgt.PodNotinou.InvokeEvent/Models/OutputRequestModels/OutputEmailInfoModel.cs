using Mediator.Dgt.PodNotinou.InvokeEvent.Helpers;
using Mediator.Dgt.PodNotinou.InvokeEvent.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models.OutputRequestModels
{
    public class OutputEmailInfo
    {
        [JsonProperty("bcc")]
        public List<string> Bcc { get; set; }

        [JsonProperty("cc")]
        public List<string> Cc { get; set; }

        [JsonProperty("configId")]
        public List<long?> ConfigId { get; set; }

        [JsonProperty("fileHashes")]
        public List<string> FileHashes { get; set; }

        [JsonProperty("plainText")]
        public string PlainText { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        public static OutputEmailInfo Create(InputEmailInfo input)
        {
            if (input == null) return null;

            return new OutputEmailInfo
            {
                Bcc = input.Bcc,//CommonHelper.CalcNullObject(input.Bcc),
                Cc = input.Cc,//CommonHelper.CalcNullObject(input.Cc),
                ConfigId = input.ConfigId,
                FileHashes = input.FileHashes,//CommonHelper.CalcNullObject(input.FileHashes),
                PlainText = input.PlainText,//CommonHelper.CalcNullObject(input.PlainText),
                Subject = input.Subject,//CommonHelper.CalcNullObject(input.Subject)
            };
        }
    }
}