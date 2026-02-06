namespace Test.Unit.Mediators.Core.Sepordeh.Wrappers.GetDepositNumberByIban.End.Models
{
    public class ResultDataModelTest
    {
        public string DepositNumber { get; set; }

        public static ResultDataModelTest Create(ResponseModelTest responseModel)
        {
            if (responseModel == null || responseModel.ResultData == null || responseModel.ResultData.PodAccount == null)
            {
                return null;
            }

            return new ResultDataModelTest
            {
                DepositNumber = responseModel.ResultData.PodAccount.DepositNumber
            };
        }
    }
}
