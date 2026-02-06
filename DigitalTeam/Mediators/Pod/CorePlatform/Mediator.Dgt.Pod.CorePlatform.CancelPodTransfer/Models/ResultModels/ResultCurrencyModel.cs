using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels;
using System.Reflection.Metadata.Ecma335;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResultModels
{
    public class ResultCurrency
    {
        public string Name { get; set; }

        public string Code { get; set; }

        public static ResultCurrency Create(ResponseCurrency data)
        {
            if (data == null)
                return null;

            return new ResultCurrency
            {
                Name = data.Name,
                Code = data.Code,
            };
        }
    }
}
