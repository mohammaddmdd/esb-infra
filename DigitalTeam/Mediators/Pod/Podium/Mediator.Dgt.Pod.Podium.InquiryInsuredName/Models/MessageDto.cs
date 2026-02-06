using Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResponseModels;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models
{
    internal class MessageDto
    {
        public Message Message { get; set; }

        public List<ResponseInsurance> InsuranceList { get; set; }

        public static MessageDto Create(Message message, List<ResponseInsurance> responseInnerResult)
        {
            if (message == null)
                return null;

            return new MessageDto()
            {
                Message = message,
                InsuranceList = responseInnerResult
            };
        }
    }
   
}
