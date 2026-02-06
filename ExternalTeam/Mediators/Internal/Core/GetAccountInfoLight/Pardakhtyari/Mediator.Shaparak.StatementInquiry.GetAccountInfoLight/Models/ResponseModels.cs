using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Shaparak.StatementInquiry.GetAccountInfoLight.Models
{
    public class Response
    {
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }

    public class ResultData
    {
        public AccountType AccountType { get; set; }
    }

    public class AccountType
    {
        public int? Code { get; set; }
        public string Description { get; set; }
        public string TreeRoot { get; set; }
        public string Name { get; set; }
    }
}
