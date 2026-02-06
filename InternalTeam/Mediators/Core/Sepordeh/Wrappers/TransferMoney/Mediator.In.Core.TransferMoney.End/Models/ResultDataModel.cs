namespace Mediator.In.Core.TransferMoney.End.Models
{
    public class ResultDataModel
    {
        public string TransactionNumber { get; set; }
        public string DocNumber { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel() 
            { 
                TransactionNumber = responseModel?.TransactionCode,
                DocNumber = responseModel?.DocumentNumber
            };
        }
    }
}


