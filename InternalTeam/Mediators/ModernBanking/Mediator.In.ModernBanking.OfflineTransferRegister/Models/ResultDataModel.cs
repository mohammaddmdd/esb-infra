using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.ModernBanking.OfflineTransferRegister.Models
{
    public class ResultDataModel
    {
        public string UniqueNumber { get; set; }
        public string CreationDateTime { get; set; }
        public string Id { get; set; }



        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                UniqueNumber = response.UniqueNumber,
                CreationDateTime = response.CreationDateTime,
                Id = response.Id
            };
        }
    }
}
