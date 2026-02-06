namespace Mediator.In.Core.LoadAccountPerBranchForCurrencyGlobal.Models
{
    public class ResultDataModel
    {
        public string AccountNumber { get; set; }
        public string AccountTitle { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                AccountNumber = response.AccountNumber,
                AccountTitle = response.AccountTitle
            };
        }
    }


}
