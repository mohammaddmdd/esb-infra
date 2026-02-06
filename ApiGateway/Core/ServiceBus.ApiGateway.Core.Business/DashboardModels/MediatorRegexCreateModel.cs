using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class MediatorRegexCreateModel
    {
        public Guid MediatorId { get; set; }
        public Guid RegexRollId { get; set; }
        public MediatorLogPort LogPort { get; set; }
        public string RegexInput { get; set; }
        public string ReplacePattern { get; set; }
        public bool IsActive { get; set; }
    }
}
