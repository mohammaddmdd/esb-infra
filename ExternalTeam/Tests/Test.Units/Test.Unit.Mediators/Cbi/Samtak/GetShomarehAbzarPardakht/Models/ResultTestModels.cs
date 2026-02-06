using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Models
{
    public class ResultTest
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public SubModels.ResultDataTest ResultData { get; set; }

        public static ResultTest Create(Message message, ResponseTest response, List<ErrorItem> errors = null)
        {
            if (message == null)
                return null;

            return new ResultTest()
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,  
                ErrorList = errors,
                ResultData = SubModels.ResultDataTest.Create(response)
            };
        }        
    }
}
