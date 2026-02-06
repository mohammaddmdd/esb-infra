namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Calculate.Models.SubModels
{
    public class ResultData
    {
        public string TransactionCode { get; set; }

        internal static ResultData Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new ResultData()
            {
                TransactionCode = inputRequest.TransactionId
            };
        }
    }
}
