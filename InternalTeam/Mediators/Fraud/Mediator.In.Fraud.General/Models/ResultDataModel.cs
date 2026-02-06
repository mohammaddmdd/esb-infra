namespace Mediator.In.Fraud.General.Models
{
    public class ResultDataModel
    {
        public object Result { get; set; }


        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.Result
            };
        }
    }
}
