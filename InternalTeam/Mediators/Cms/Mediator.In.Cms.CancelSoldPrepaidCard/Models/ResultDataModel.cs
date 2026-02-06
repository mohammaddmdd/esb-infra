namespace Mediator.In.Cms.CancelSoldPrepaidCard.Models
{
    public class ResultDataModel
    {
        
        public string DocumentTrxNumber { get; set; }
        public string FeeTrxNumber { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                DocumentTrxNumber = responseModel.DocumentTrxNumber,
                FeeTrxNumber = responseModel.FeeTrxNumber,
            };
        }
    }
}