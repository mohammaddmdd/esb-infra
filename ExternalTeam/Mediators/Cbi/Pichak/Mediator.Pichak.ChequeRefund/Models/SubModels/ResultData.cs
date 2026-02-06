namespace Mediator.Pichak.ChequeRefund.Models.SubModels
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }

        public static ResultData Create(string resultTraceId)
        {
            return new ResultData
            {
                RequestTraceId = resultTraceId
            };
        }
    }
}
