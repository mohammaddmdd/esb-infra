namespace Mediator.In.Core.ChangeCustomerNumber.Models
{
    public class ResultDataModel
    {
        public string OldCustomerNumber { get; set; }
        public string NewCustomerNumber { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                OldCustomerNumber = response.OldCustomerNumber,
                NewCustomerNumber = response.NewCustomerNumber
            };
        }
    }
}

