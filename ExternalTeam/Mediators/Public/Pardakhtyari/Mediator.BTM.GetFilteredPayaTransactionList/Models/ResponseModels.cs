
using System.Collections.Generic;
using Mediator.BTM.GetFilteredPayaTransactionList.Models.SubModels;

namespace Mediator.BTM.GetFilteredPayaTransactionList.Models
{
    public class Response
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public List<PayaTransactionResponse> ResultData { get; set; } = new List<PayaTransactionResponse>();
    }
}
