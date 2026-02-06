namespace Test.Unit.Mediators.Cms.CreditCard.CloseCardAccount.Models
{
    public class ResultDataModelTest
    {
        public string CardAccountStateType { get; set; }
        public string CardAccountStateTitle { get; set; }
        public string CardAccountNextState { get; set; }
        public string CardAccountNextStateTitle { get; set; }

        public static ResultDataModelTest Create(ResponseModelTest responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModelTest
            {
                CardAccountStateType = responseModel.CardAccountStateType,
                CardAccountStateTitle = responseModel.CardAccountStateTitle,
                CardAccountNextState = responseModel.CardAccountNextState,
                CardAccountNextStateTitle = responseModel.CardAccountNextStateTitle
            };
        }
    }
}
