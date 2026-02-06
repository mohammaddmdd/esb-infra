namespace Mediator.In.Core.GroupPaymentContinue.Models
{
    public class ResultDataModel
    {
        public string Identifier { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null) return null;
            return new ResultDataModel() { Identifier = responseModel.Identifier }; 
        }
    }
}


