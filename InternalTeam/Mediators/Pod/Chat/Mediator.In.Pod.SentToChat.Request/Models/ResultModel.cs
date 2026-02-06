using System.Collections.Generic;

namespace Mediator.In.Pod.SentToChat.Request.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

    }
}
