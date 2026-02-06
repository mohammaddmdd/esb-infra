namespace Mediator.Ex.Safteh.PromissoryFinalize.Order.Models
{
    public class SatnaOutputRequest
    {
        public long Amount { get; set; }

        public string UserId { get; set; }

        public string DestionationDepNum { get; set; }

        public string RecieverName { get; set; }

        public string RecieverLastName { get; set; }

        public string SourceDepNum { get; set; }

        public string Description { get; set; }
        
        public string TransactionId { get; set; }

        public bool IsAutoVerify { get; set; }

        public string TransactionBillNumber { get; set; }        

        public string DetailType { get; set; }

        public string TransactionDate { get; set; }

        public string SenderReturnDepositNumber { get; set; }

        public string SenderCustomerNumber { get; set; }

        public string DestBankCode { get; set; }

        public string CommissionDepositNumber { get; set; }

        public bool? IsFromBox { get; set; }

        public string SenderShahabCode { get; set; }

        public string SenderPostalCode { get; set; }

        public string SenderNationalCode { get; set; }

        public string SenderNameOrCompanyType { get; set; }

        public string SenderFamilyNameOrCompanyName { get; set; }

        public string SentToCentralBankIban { get; set; }

        public static SatnaOutputRequest Create(InputRequest inputRequest, string destionationDepNum, string recieverName, string recieverlastName)
        {
            if (inputRequest is null)
                return null;

            return new SatnaOutputRequest()
            {
                Amount = inputRequest.Amount,
                DestionationDepNum = destionationDepNum,
                RecieverName = recieverName,
                RecieverLastName = recieverlastName,
                SourceDepNum = inputRequest.SourceDepNum,
                Description = inputRequest.Description,
                TransactionId = inputRequest.TransactionId,
                IsAutoVerify = false,
                TransactionBillNumber = inputRequest.RequestId,
                DetailType = inputRequest.DetailType,
                TransactionDate = inputRequest.TransactionDate,
                SenderReturnDepositNumber = inputRequest.SenderReturnDepositNumber,
                SenderCustomerNumber = inputRequest.SenderCustomerNumber,
                DestBankCode = inputRequest.DestBankCode,
                CommissionDepositNumber = inputRequest.CommissionDepositNumber,
                IsFromBox = inputRequest.IsFromBox,
                SenderShahabCode = inputRequest.SenderShahabCode,
                SenderPostalCode = inputRequest.SenderPostalCode,
                SenderNationalCode = inputRequest.SenderNationalCode,
                SenderNameOrCompanyType = inputRequest.SenderNameOrCompanyType,
                SenderFamilyNameOrCompanyName = inputRequest.SenderFamilyNameOrCompanyName,
                SentToCentralBankIban = inputRequest.SentToCentralBankIban,
                UserId = inputRequest.UserId                
            };
        }
    }

    public class SsoOutputRequest
    {
        public string DataToBeSigned { get; set; }

        public string DataToBeDisplayed { get; set; }

        public static SsoOutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;
            return new SsoOutputRequest
            {
                DataToBeSigned = inputRequest.SignedIssuePdf,
                DataToBeDisplayed = inputRequest.DataToBeDisplayed
            };
        }
    }
}
