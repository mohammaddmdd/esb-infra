namespace Mediator.In.Core.InquiryTransaction.Models
{
    public class ResultDataModel
    {
        public ResultData Result { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response == null)
            {
                return null;
            }

            return new ResultDataModel
            {
            };
        }
    }

    public class ResultData
    {
    }
}
