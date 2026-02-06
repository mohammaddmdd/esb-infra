using Newtonsoft.Json;

namespace Mediator.Ex.Iran.Insurance.RegisterInstallment.Models.SubModels
{
    public class ResultData
    {
        public string ControlCodeResult { get; set; }

        public string Amount { get; set; }
        
        public string ResponseMessage { get; set; }

        public decimal? ErrorCode { get; set; }
       
        public static ResultData Set(Response response)
        {
            if (response?.ResultData is null)
                return null;

            return new ResultData
            {
                ControlCodeResult = response.ResultData.ControlCodeResult,
                Amount = response.ResultData.Amount,
                ResponseMessage = response.ResultData.ResponseMessage,
                ErrorCode = response.ResultData.ErrorCode                
            };
        }
    }

    public class ResponseResultData
    {
        [JsonProperty("controlCodeResult")]
        public string ControlCodeResult { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("responseMessage")]
        public string ResponseMessage { get; set; }

        [JsonProperty("errorCode")]
        public decimal? ErrorCode { get; set; }        
    }
}
