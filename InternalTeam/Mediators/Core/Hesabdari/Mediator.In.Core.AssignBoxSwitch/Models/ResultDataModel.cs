namespace Mediator.In.Core.AssignBoxSwitch.Models
{
    public class ResultDataModel
    {
        public string Id { get; set; }

        public string AccountNumber { get; set; }

        public string Creditor { get; set; }

        public string BranchId { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel()
            {
                Id = responseModel.Id,
                AccountNumber = responseModel.AccountNumber,
                Creditor = responseModel.Creditor,
                BranchId = responseModel.BranchId
            };
        }
    }
}
