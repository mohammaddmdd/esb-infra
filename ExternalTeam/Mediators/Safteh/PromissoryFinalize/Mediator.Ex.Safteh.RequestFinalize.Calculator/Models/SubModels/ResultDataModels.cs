namespace Mediator.Ex.Safteh.RequestFinalize.Calculator.Models.SubModels
{
    public class ResultData
    {
        public string TransactionCode { get; set; }

        internal static ResultData Create(Response response)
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
