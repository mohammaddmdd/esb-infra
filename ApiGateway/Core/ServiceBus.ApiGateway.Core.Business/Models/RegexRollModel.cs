using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class RegexRollModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Pattern { get; set; }
        public static RegexRollModel Set(RegexRoll model)
        {
            if (model == null)
                return null;
            return new RegexRollModel {
                Id=model.Id,
                Name=model.Name,
                Pattern=model.Pattern
            };
        }
    }
}
