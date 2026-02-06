namespace Test.Unit.Mediators.Core.Sepordeh.GetDepositNumberByIban.Models
{
    public class ResultDataModelTest
    {
        public string DepositNumber { get; set; }

        public static ResultDataModelTest Create(DepositNumberVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModelTest
            {
                DepositNumber = responseModel.DepositNumber
            };
        }
    }
}