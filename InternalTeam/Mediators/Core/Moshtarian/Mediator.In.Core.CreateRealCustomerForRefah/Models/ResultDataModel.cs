namespace Mediator.In.Core.CreateRealCustomerForRefah.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {

            if (responseModel == null || !string.IsNullOrEmpty(responseModel.errorMessage))
                return null;

            return new ResultDataModel
            {
                CustomerNumber = responseModel.CustomerNumber
            };
        }
    }
}