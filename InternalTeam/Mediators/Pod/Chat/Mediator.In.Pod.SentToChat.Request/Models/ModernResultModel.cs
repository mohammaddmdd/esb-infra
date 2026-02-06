using System.Collections.Generic;

namespace Mediator.In.Pod.SentToChat.Request.Models
{
    public class ModernResultModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public Result ResultData { get; set; }
    }

    public class Result
    {
        public string Otp { get; set; }
    }
}
