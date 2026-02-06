namespace Mediator.In.Core.DoPayment.Models
{
    public class ResultDataModel
    {
        public string TransactionId { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                TransactionId = response.Identifier
            };
        }
    }
    
}
