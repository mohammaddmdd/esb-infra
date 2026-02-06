namespace Mediator.In.Core.SepahTransferMoney.End.Models
{
    public class ResultDataModel
    {
        public string TransactionCode { get; set; }
        public long CurrentAmount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel, long currentAmount)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel() 
            { 
                TransactionCode = responseModel.TransactionCode,
                CurrentAmount = currentAmount
            };
        }
    }
}


