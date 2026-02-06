namespace Mediator.In.Core.UpdateCustomerInformation.Models
{
    public class ResultDataModel
    {
        public string  CustomerNumber { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CustomerNumber = response.CustomerNumber
            };
        }
    }
}
