namespace Mediator.In.Core.BoxStampAccountNumber.Models
{
    public class ResultDataModel
    {
        public string BoxStampAccountNumber { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel()
            {
                BoxStampAccountNumber = responseModel.BoxStampAccountNumber
            };
        }
    }
}


