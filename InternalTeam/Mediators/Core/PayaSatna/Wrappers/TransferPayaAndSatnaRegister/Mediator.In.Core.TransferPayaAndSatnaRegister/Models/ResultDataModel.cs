namespace Mediator.In.Core.TransferPayaAndSatnaRegister.Models
{
    public class ResultDataModel
    {
        public string Amount { get; set; }

        public string RecieverFullName { get; set; }

        public string DestinationIban { get; set; }

        public string Description { get; set; }

        public string TransactionDate { get; set; }

        public string TransactionCode { get; set; }

        public string ReferenceNumber { get; set; }


        public static ResultDataModel Create(InputRequestModel inputRequestModel, ResponseModel response)
        {
            if (response == null || string.IsNullOrEmpty(response.TransactionCode))
            {
                return null;
            }

            return new ResultDataModel
            {
                Amount = response.Amount,
                RecieverFullName = string.IsNullOrEmpty(response.RecieverFullName) ? response.RecieverName + " " + response.RecieverLastName : response.RecieverFullName,
                DestinationIban = string.IsNullOrEmpty(response.DestinationIban) ? response.DestinationDepNum : response.DestinationIban,
                Description = string.IsNullOrEmpty(response.Description) ? inputRequestModel.Description : response.Description,
                TransactionCode = response.TransactionCode,
                ReferenceNumber = string.IsNullOrEmpty(response.EndToEndId) ? response.UserReferenceNumber : response.EndToEndId,
                TransactionDate = response.TransactionDate
            };
        }
    }
}