using Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SaftehV1.PromissoryPublishFinalize.Calculator.Models
{
    public class PromissoryPublishOutputRequest
    {
        public string RequestId { get; set; }

        public string SignedPdf { get; set; }

        public long PaymentId { get; set; }

        public string ClientInfo { get; set; }

        public string TransactionId { get; set; }

        public string PromissoryId { get; set; }

        public string UnSignedPdf { get; set; }

        public string SatnaTransactionId { get; set; }

        public static PromissoryPublishOutputRequest Create(InputRequest inputRequest, BankSignResultData bankSignResult, long paymentId, string promissoryId, string unSignedPdf)
        {
            if (inputRequest is null || bankSignResult is null)
                return null;

            return new PromissoryPublishOutputRequest()
            {
                RequestId = inputRequest.RequestId,
                SignedPdf = bankSignResult.SignedData,
                ClientInfo = inputRequest.ClientInfo,
                PaymentId = paymentId,
                TransactionId = inputRequest.TransactionId,
                PromissoryId = promissoryId,
                UnSignedPdf = unSignedPdf
            };
        }
    }

    public interface ISatnaOutputRequest { };

    public class SatnaOutputRequest : ISatnaOutputRequest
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

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsFromBox { get; set; }

        public string SenderShahabCode { get; set; }

        public string SenderPostalCode { get; set; }

        public string SenderNationalCode { get; set; }

        public string SenderNameOrCompanyType { get; set; }

        public string SenderFamilyNameOrCompanyName { get; set; }

        public string SentToCentralBankIban { get; set; }

        public static SatnaOutputRequest Create(InputRequest inputRequest, string destionationDepNum, string recieverName, string recieverlastName, string newTrxId, bool isPod = false)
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
                TransactionId = newTrxId,
                IsAutoVerify = isPod,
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
}
