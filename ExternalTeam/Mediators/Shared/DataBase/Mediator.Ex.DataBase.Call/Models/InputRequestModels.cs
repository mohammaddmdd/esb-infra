using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;

namespace Mediator.Ex.DataBase.Call.Models
{
    public class InputRequest
    {
        public string requestId { get; set; }
        public string ConnectionName { get; set; }
        public int Timeout { get; set; }
        public int MaxRetryCount { get; set; }
        public string CommandText { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
        public DbKind DbKind { get; set; }
        public DbCommandOperator CommandOperator { get; set; }
        public bool UseSingletonConnection { get; set; }
        public bool IsSyncCall { get; set; }
    }
}
