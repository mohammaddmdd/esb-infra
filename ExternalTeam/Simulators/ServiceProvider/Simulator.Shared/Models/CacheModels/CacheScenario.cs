using Simulator.Shared.Enums;
using Simulator.Shared.Models.EntityModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace Simulator.Shared.Models.CacheModels
{
    public class CacheScenario
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
        public string ResponseBody { get; set; }
        public string ContentType { get; set; }
        public State State { get; set; }
        public long ModuleApiId { get; set; }
        public string ResponseHeader { get; set; }
        public virtual List<CacheCondition> Conditions { get; set; }

        public Scenario ToEntity()
        {
            return new Scenario()
            {
                Conditions = Conditions.Select(c => c.ToEntity()).ToList(),
                ContentType = ContentType,
                Description = Description,
                HttpStatusCode = HttpStatusCode,
                ModuleApiId = ModuleApiId,
                Name = Name,
                ResponseBody = ResponseBody,
                ResponseHeader = ResponseHeader,
                State = State
            };
        }
    }
}
