namespace Mediator.In.Core.NewDepositTransaction.Models
{
    public class ResultDataModel
    {
        public string ReportContent { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                ReportContent = responseModel.ReportContent
            };
        }
    }
}
