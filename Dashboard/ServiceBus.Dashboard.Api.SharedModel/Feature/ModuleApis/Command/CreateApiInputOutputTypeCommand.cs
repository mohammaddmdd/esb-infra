using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.ModuleApis.Command
{
    public class CreateApiInputOutputTypeCommand
    {
        public Guid BankId { get; set; }
        public string Description { get; set; }
        public string Cs { get; set; }
        public bool IsOutput { get; set; }
        public bool IsActive { get; set; }
    }
}
