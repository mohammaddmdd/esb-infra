using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPodTransfer.Models.ResultModels
{
    public class ResultWallet
    {
        public string Code { get; set; }
        public string Name { get; set; }


        public static ResultWallet Create(ResponseWallet data)
        {
            if (data == null)
                return null;

            return new ResultWallet
            {
                Code = data.Code,
                Name = data.Name,
            };

        }
    }
}
