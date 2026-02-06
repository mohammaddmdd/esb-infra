namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckIsInGreylistByCustomerNumber.Models
{
    public class CheckIsInGreylistOutputRequestModel
    {
        public static CheckIsInGreylistRequestModel CreateCheckIsInGreylistRequestModel(string customerNumber)
        {
            if (customerNumber == null)
                return null;

            return new CheckIsInGreylistRequestModel()
            {
                CustomerNumber = customerNumber
            };
        }
    }
}
