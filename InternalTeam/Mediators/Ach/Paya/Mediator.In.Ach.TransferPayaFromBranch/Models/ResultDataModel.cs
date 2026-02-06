using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Ach.TransferPayaFromBranch.Models
{
    public class ResultDataModel
    {
        public string Amount { get; set; }
        public string RecieverFullName { get; set; }
        public string DestinationIban { get; set; }
        public string Description { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionId { get; set; }
        public string EndToEndId { get; set; }
        public string TransactionCode { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null || responseModel.CTRecordModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Amount = responseModel.CTRecordModel.Amount.ToSafeString(),
                RecieverFullName = responseModel.CTRecordModel.CreditorName,
                DestinationIban = responseModel.CTRecordModel.CreditorIban,
                Description = responseModel.CTRecordModel.Description,
                TransactionDate = responseModel.CTRecordModel.DueDate.ToSafeString(),
                TransactionId = responseModel.CTRecordModel.TransactionId,
                EndToEndId = responseModel.CTRecordModel.EndToEndIdentification,
                //TransactionCode = responseModel.CTRecordModel.TransactionCode
            };
        }
    }
}
