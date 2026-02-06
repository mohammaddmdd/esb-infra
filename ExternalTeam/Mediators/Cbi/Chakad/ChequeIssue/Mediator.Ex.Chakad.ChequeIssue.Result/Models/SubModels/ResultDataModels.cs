namespace Mediator.Ex.Chakad.ChequeIssue.Result.Models.SubModels
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }

        public string ChakadCode { get; set; }

        public static ResultData Create(Response response, string chakadCode)
        {
            if (response?.ResultData is null)
                return null;

            return new ResultData
            {
                ChakadCode = chakadCode,
                RequestTraceId  = response.ResultData.RequestTraceId
            };
        }
    }
}
