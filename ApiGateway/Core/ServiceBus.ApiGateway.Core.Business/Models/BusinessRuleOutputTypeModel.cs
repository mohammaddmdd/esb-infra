using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record BusinessRuleOutputTypeModel
    {
        public Guid Id { get; set; }
        public List<string> Items { get; set; }
        public bool IsBlackList { get; set; }

        public static BusinessRuleOutputTypeModel Set(BusinessRuleOutputType dbModel)
        {
            if (dbModel == null)
                return null;

            return new BusinessRuleOutputTypeModel
            {
                Id = dbModel.Id,
                Items = dbModel.Items?.SplitString(",").ToList(),
                IsBlackList = dbModel.IsBlackList
            };
        }
    }
}
