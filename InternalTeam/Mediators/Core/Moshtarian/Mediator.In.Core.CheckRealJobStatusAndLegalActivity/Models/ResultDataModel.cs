namespace Mediator.In.Core.CheckRealJobStatusAndLegalActivity.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }
        public bool IsValid { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CustomerNumber = responseModel.CustomerNumber,
                IsValid = responseModel.IsValid
            };
        }
    }
}
