namespace Mediator.In.Core.CheckCommercialDeposit.Models
{
    public class ResultDataModel
    {
        public bool IsCommercialDeposit { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                IsCommercialDeposit = response.IsCommercialDeposit.ToLower() == "true"
            };
        }
    }
}
