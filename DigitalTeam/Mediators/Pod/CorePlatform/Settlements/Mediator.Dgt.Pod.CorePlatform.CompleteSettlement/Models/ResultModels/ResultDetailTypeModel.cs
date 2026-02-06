using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResultModels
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

            return new ResultDetailType()
            {
               Id = data.Id,
               Code = data.Code,
               Name = data.Name
            };
        }

    }
}
