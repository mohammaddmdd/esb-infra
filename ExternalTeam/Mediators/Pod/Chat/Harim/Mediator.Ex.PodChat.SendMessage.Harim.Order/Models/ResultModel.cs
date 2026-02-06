using System.Collections.Generic;
using Mediator.Ex.PodChat.SendMessage.Harim.Order.Shared;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;
namespace Mediator.Ex.PodChat.SendMessage.Harim.Order.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SuccessResult ResultData { get; set; }

        internal static Result Create(GenerateOtpResponse generateOtpResponse)
        {
            if (generateOtpResponse == null)
                return null;
            
            return new Result
            {
                IsSuccess = generateOtpResponse.RsCode == (int)RsCodeTypes.SuccessResult,
                Message = generateOtpResponse.Message,
                RsCode = generateOtpResponse.RsCode,
                ResultData = generateOtpResponse.RsCode == (int)RsCodeTypes.SuccessResult 
                ? SuccessResult.Create(generateOtpResponse) 
                : null
            };
          
        }
    }
}
