namespace Mediator.Core.GetDepositNumberByIban.Models
{
    public class ResultDataModel
    {
        public string DepositNumber { get; set; }

        public static ResultDataModel Create(DepositNumberVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DepositNumber = responseModel.DepositNumber
            };
        }
    }
}