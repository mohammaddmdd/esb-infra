namespace Mediator.In.Core.GroupPaymenAccountInfoInquiry.Models
{
    public class ResultDataModel
    {
        public string AccountNumber { get; set; }
        public string OwnerType { get; set; }
        public string DepositNumber { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                AccountNumber = responseModel.AccountNumber,
                OwnerType = responseModel.OwnerType,
                DepositNumber = responseModel.DepositNumber,
            };
        }
    }
}

