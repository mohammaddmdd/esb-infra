namespace Mediator.In.Core.ElectronicBillFinalizeNotif.Models
{
    public class ResultDataModel
    {
        public string ResponseMessage { get; set; }


        public static ResultDataModel Create(ElectronicBillFinalizeNotifyVO responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                ResponseMessage = responseModel.ResponseMessage
            };
        }
    }
}