namespace Mediator.In.Ach.TransferPaya.Start.Models
{
    public static class OutputRequestModel
    {
        public static SearchCustomerByNumber CreateSearchCustomerByNumber(string customernumber)
        {
            if (string.IsNullOrEmpty(customernumber))
                return null;

            return new SearchCustomerByNumber()
            {
                CustomerNumber = customernumber
            };
        }
    }
}
