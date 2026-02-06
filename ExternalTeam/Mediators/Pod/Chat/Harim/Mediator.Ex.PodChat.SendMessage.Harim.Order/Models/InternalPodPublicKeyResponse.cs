using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.PodChat.SendMessage.Harim.Order.Models
{
    public class InternalPodPublicKeyResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public string RequestId { get; set; }

        public List<InternalEsbResult> ResultData { get; set; }
    }
}
