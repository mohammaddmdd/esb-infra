using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Cms.GetCustomerNumberByCard.Models
{
    public class ResultDataModel
    {
        public string CardOwnerCustomerNumber { get; set; }
        public string CardHolderCustomerNumber { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Mobile { get; set; }
        public static ResultDataModel Set(ResultModel CardInformationResponseModel)
        {
            return new ResultDataModel
            {
                CardOwnerCustomerNumber = CardInformationResponseModel?.ResultData?.CardOwnerCustomerNumber,
                CardHolderCustomerNumber = CardInformationResponseModel?.ResultData?.CardHolderCustomerNumber,
            };
        }
    }
}
