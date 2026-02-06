using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodChat.CreateThreadSendMessageEnc.Models
{
    public class GetPublicKeyResponse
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

        public string ExpireTime { get; set; }

        public string Identifier { get; set; }

        public string Algorithm { get; set; }

        public string ClientId { get; set; }

        public string PublicKey { get; set; }

        public string UserIdentity { get; set; }

        public string KeyFormat { get; set; }

        public string Error { get; set; }

        public string ErrorDescription { get; set; }
    }
}
