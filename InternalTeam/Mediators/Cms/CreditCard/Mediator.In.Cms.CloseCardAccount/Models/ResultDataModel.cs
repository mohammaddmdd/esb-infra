namespace Mediator.In.Cms.CloseCardAccount.Models
{
    public class ResultDataModel
    {
        public string CardAccountStateType { get; set; }
        public string CardAccountStateTitle { get; set; }
        public string CardAccountNextState { get; set; }
        public string CardAccountNextStateTitle { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CardAccountStateType = responseModel.CardAccountStateType,
                CardAccountStateTitle = responseModel.CardAccountStateTitle,
                CardAccountNextState = responseModel.CardAccountNextState,
                CardAccountNextStateTitle = responseModel.CardAccountNextStateTitle
            };
        }
    }
}
