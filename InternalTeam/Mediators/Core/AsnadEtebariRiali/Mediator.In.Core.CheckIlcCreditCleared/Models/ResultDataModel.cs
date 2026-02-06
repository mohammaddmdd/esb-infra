namespace Mediator.In.Core.CheckIlcCreditCleared.Models
{
    public class ResultDataModel
    {
        public bool Cleared { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Cleared = responseModel.Cleared
            };
        }
    }
}
