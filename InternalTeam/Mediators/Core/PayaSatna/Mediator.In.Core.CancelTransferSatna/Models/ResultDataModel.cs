namespace Mediator.In.Core.CancelTransferSatna.Models
{
    public class ResultDataModel
    {
        public string SenderReturnDepositNumber { get; set; }
        public string SenderCustomerNumber { get; set; }
        public string SenderName { get; set; }
        public string SenderLastName { get; set; }
        public string Amount { get; set; }
        public string RecieverName { get; set; }
        public string RecieverLastName { get; set; }
        public string DestBankName { get; set; }
        public string DestBranchName { get; set; }
        public string RecieverDepositNumber { get; set; }
        public string UserReferenceNumber { get; set; }
        public string CreationTime { get; set; }
        public string UserName { get; set; }
        public string CreationDate { get; set; }
        public string TransactionCode { get; set; }
        public string TransactionChannelType { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                SenderReturnDepositNumber = responseModel.SenderReturnDepositNumber,
                SenderCustomerNumber = responseModel.SenderCustomerNumber,
                SenderName = responseModel.SenderName,
                SenderLastName = responseModel.SenderLastName,
                Amount = responseModel.Cost,
                RecieverName = responseModel.RecieverName,
                RecieverLastName = responseModel.RecieverLastName,
                DestBankName = responseModel.DestBankName,
                DestBranchName = responseModel.DestBranchName,
                RecieverDepositNumber = responseModel.RecieverDepositNumber,
                UserReferenceNumber = responseModel.UserReferenceNumber,
                CreationTime = responseModel.CreationTime,
                UserName = responseModel.UserName,
                CreationDate = responseModel.CreationDate,
                TransactionCode = responseModel.transactionCode,
                TransactionChannelType = responseModel.TransactionChannelType,
            };
        }
    }
}
