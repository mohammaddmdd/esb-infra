namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Models.SubModels
{
    public class ResultData
    {
        public string TransactionCode { get; set; }

        public static ResultData Create(Response response)
        {
            if (response is null)
                return null;

            return new ResultData()
            {
                TransactionCode = response.TransactionId
            };
        }
    }
}
