namespace Mediator.In.Core.CalculateLoanPenalty.Models
{
    public class ResultDataModel
    {
        public string Penalty { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Penalty = response.Penalty
            };
        }
    }

   
}
