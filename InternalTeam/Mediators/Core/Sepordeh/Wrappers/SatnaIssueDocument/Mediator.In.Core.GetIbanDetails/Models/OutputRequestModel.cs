using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.GetIbanDetails.Models
{
    public class OutputRequestModel
    {
        public string DepositNumOrIban { get; set; }

        public static string Create(InputRequestModel inputRequestModel)
        {
            return new OutputRequestModel
            {
                DepositNumOrIban = inputRequestModel.DocumentItem.FirstOrDefault(i => (i.IsDebtor == false || i.IsDeptor == false)).AccountNumber
            }.ToJson();
        }
    }

}
