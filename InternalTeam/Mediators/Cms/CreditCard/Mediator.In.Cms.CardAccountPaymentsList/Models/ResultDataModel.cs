using Mediator.In.Cms.CardAccountPaymentsList.Models.ResultModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Cms.CardAccountPaymentsList.Models
{
    public class ResultData
    {
        public string CardHolderFullName { get; set; }

        public string CustomerNumber { get; set; }

        public List<ResultPaymentsList> PaymentsList { get; set; }

        public static ResultData Create(Response response)
        {
            if (response == null)
                return null;
            
            return  new ResultData()
            {
                CardHolderFullName = response.CardHolderFullName,
                CustomerNumber = response.CustomerNumber,
                PaymentsList = response.PaymentsList?.Select(ResultPaymentsList.Create).ToList()
            };
        }
    }
}