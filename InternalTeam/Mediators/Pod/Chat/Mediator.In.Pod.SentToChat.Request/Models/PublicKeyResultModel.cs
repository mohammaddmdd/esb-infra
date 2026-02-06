using System.Collections.Generic;

namespace Mediator.In.Pod.SentToChat.Request.Models
{
    public class PublicKeyResultModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public string RequestId { get; set; }

        public List<EsbResult> ResultData { get; set; }

    }

    public class EsbResult
    {
        public string KeyId { get; set; }

        public string Identifier { get; set; }

        public string PublicKey { get; set; }

        public string UserIdentity { get; set; }


    }
}
