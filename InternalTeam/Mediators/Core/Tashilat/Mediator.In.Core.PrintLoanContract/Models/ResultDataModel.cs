namespace Mediator.In.Core.PrintLoanContract.Models
{
    public class ResultDataModel
    {
        public string FileNumber { get; set; }

        public static ResultDataModel Create(PrintLoanContractVO responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                FileNumber = responseModel.FileNumber,
            };
        }
    }
}
