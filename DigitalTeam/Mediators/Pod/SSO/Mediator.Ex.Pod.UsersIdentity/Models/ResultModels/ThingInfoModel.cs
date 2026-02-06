using Mediator.Ex.Pod.UsersIdentity.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Pod.UsersIdentity.Models.ResultModels
{
    public class ResultThingInfo
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public bool? Active { get; set; }

        public static ResultThingInfo Set(ResponseThingInfo response)
        {
            if (response == null)
                return null;

            return new ResultThingInfo()
            {
                Type = response.Type,
                Active = response.Active,
                Id = response.Id,
                Name = response.Name
            };
        }
    }
}
