namespace Mediator.In.Core.CreateLegalCustomer.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }
       
        public static ResultDataModel Set(SearchCustomerVO response)
        {
            if (response == null)
                return null;

            return new ResultDataModel
            {
                CustomerNumber = response.CustomerNumber,
            };
        }
    }
}