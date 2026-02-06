using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.PayFacility.Models.TransactionModels
{
    public class PayFacilityTransaction : TransactionObject
    {
        #region InputRequest

        public string UserId { get; set; }

        public decimal? Amount { get; set; }

        public string FacilityType { get; set; }

        public string BankAccount { get; set; }
        public string SourceDepositNumber { get; set; }

        #endregion

        #region Response

        public string ReferenceNumber { get; set; }

        #endregion

        public string TransactionId { get; set; }

        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string InsertDate { get; set; }

        public string ErrorCode { get; set; }

        public string TransactionType { get; set; }

        public string Message { get; set; }

        public string RequestZone { get; set; }
        public string CoreAccountNumber { get; set; }
        public string CoreAccountType { get; set; }
        public string FileNumber { get; set; }
        public string Location { get; set; }
        public string EffectiveDate { get; set; }


        public static PayFacilityTransaction Create(InputRequest inputRequest, string bankAccount, string type, string CoreAccountNumber, string coreAccountType, string fileNumber, string location, string effectiveDate)
        {
            return new PayFacilityTransaction
            {
                TransactionId = inputRequest.TransactionId,
                Amount = inputRequest.Amount,
                UserId = inputRequest.UserId,
                SourceDepositNumber = inputRequest.SourceDepositNumber,
                FacilityType = type,
                BankAccount = bankAccount,
                CoreAccountNumber = CoreAccountNumber,
                CoreAccountType = coreAccountType,
                FileNumber = fileNumber,
                Location = location,
                EffectiveDate = effectiveDate
            };
        }
    }
}