

namespace Mediator.In.Core.CancelTransferScore.Models
{
    public class ResultDataModel
    {
        public string UsecaseName { get; set; }
        public string Identifier { get; set; }
        public string Message { get; set; }
        public string Amount { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                UsecaseName = responseModel.UsecaseName,
                Identifier = responseModel.Identifier,
                Message = responseModel.Message,
                Amount = responseModel.Amount
            };
        }
    }
}
