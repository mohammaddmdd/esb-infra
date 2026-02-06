namespace Mediator.In.Core.ManageBoxSwitch.Models
{
    public class ResultDataModel
    {
        public string Id { get; set; }
        public string Amount { get; set; }
        public string AccountNumber { get; set; }
        public string Currency { get; set; }
        public string Creditor { get; set; }
        public string BranchId { get; set; }
        public string BranchCode { get; set; }
        public string BranchName { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Id = responseModel.Id,
                Amount = responseModel.Amount,
                AccountNumber = responseModel.AccountNumber,
                Currency = responseModel.Currency,
                Creditor = responseModel.Creditor,
                BranchId = responseModel.BranchId,
                BranchCode = responseModel.BranchCode,
                BranchName = responseModel.BranchName
            };
        }
    }
}