using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class ObjectStateResponse
    {
        public string Code { get; set; }

        public string Title { get; set; }

        public int? StateType { get; set; }
    }

    public class ObjectStateResult
    {
        public string Code { get; set; }

        public string StateType { get; set; }

        public string Title { get; set; }

        public static ObjectStateResult Create(ObjectStateResponse objectState)
        {
            if (objectState is null)
                return null;
            return new ObjectStateResult
            {
                Code = objectState.Code,
                Title = objectState.Title,
                StateType = objectState.StateType != null ? objectState.StateType.ToString() : null,
            };
        }
    }
}
