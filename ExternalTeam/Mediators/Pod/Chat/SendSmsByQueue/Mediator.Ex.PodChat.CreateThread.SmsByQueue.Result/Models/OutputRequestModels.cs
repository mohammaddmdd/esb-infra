using System.ComponentModel;

namespace Mediator.Ex.PodChat.CreateThread.SmsByQueue.Result.Models
{
    public class OutputRequest
    {
        [Description("متن پیام")]
        public string MessageBody { get; set; }

        [Description("شناسه ترد")]
        public ulong SubjectId { get; set; }

        [Description("کلید عمومی رمزنگاری")]
        public string PublicKey { get; set; }

        [Description("شناسه رمزنگاری پاد")]
        public string KeyId { get; set; }

        [Description("توکن ارسال کننده")]
        public string BotId { get; set; }

        [Description("فضای انحصاری اپ ها")]
        public string ContactType { get; set; }

        [Description("متن پیامک")]
        public string SmsBody { get; set; }

        public static OutputRequest Set(InputRequest inputRequest, InputRequestInternalGetKey getKey, InputRequestInternalThread thread)
        {
            if (inputRequest == null ||  thread?.ResultData == null) return null;

            return new OutputRequest
            {
                MessageBody = inputRequest.MessageBody,
                BotId = inputRequest.BotId,
                ContactType = inputRequest.ContactType,
                KeyId = getKey?.KeyId,
                PublicKey = getKey?.PublicKey,
                SubjectId = thread.ResultData.SubjectId,
                SmsBody= inputRequest.SmsBody
            };
        }
    }
}
