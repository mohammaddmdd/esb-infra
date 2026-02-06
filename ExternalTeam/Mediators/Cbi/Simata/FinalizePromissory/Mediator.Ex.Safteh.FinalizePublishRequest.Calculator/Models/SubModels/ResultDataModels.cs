
namespace Mediator.Ex.Safteh.FinalizePublishRequest.Calculator.Models.SubModels
{
    public class ResultData
    {
        public string TransactionCode { get; set; }

        internal static ResultData Set(Response response)
        {
            if (response == null)
                return null;

            return new ResultData()
            {//TODO:Check value
                TransactionCode = response.TransactionId
            };
        }
    }
}
