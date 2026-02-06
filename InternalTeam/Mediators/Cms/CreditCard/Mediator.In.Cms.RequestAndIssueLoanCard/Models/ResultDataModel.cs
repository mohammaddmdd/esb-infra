namespace Mediator.In.Cms.RequestAndIssueLoanCard.Models
{
    public class ResultDataModel
    {
        public string CardPAN { get; set; }
        public string ExpireDate { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CardPAN = responseModel.CardPAN,
                ExpireDate = responseModel.ExpireDate
            };
        }
    }
}