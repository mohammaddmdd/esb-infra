using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Charging.ChargeInfo.Models
{
    public class ResultDataModel
    {
        public List<ProductItem> ProductItems { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                ProductItems = response.ProductItems.JsonDeserialize<List<ProductItem>>()
            };
    }
    }
    }

   
