using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Models
{
    public class MediatorRegexDTO
    {
        public Guid Guid { get; set; }
        public Guid RegexRollId { get; set; }
        public MediatorLogPort LogPort { get; set; }
        public string RegexInput { get; set; }
        public string ReplacePattern { get; set; }
        public string RegexRollDescription { get; set; }
        public string RegexRollPattern { get; set; }
        public string RegexRollName { get; set; }
        public bool IsActive { get; set; }

    }
}