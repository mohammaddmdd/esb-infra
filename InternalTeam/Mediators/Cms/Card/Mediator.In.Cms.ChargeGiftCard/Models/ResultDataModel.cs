namespace Mediator.In.Cms.ChargeGiftCard.Models
{
    public class ResultDataModel
    {
        public string DocumentTrxNumber { get; set; }
        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DocumentTrxNumber = responseModel.DocumentTrxNumber
            };
        }
    }
}