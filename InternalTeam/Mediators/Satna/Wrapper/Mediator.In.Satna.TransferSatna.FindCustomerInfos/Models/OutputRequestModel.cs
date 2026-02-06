namespace Mediator.In.Satna.TransferSatna.FindCustomerInfos.Models
{
    public static class OutputRequestModel
    {
        public static SearchCustomerByNumberInputRequest CreateSearchCustomerByNumber(string customernumber)
        {
            if (string.IsNullOrEmpty(customernumber))
                return null;

            return new SearchCustomerByNumberInputRequest()
            {
                CustomerNumber = customernumber
            };
        }
    }
}
