using Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResultModels
{
    public class ResultDetailType
    {
        public long? Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public static ResultDetailType Create(ResponseDetailType data) 
        {
            if (data == null)
                return null;

            return new ResultDetailType
            {
                Code = data.Code,           
                Name = data.Name,       
                Id = data.Id,       
            };

        }
    }
}
