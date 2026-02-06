using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPayFacility.Models.TransactionModels
{
    public class PayFacilityTransaction : TransactionObject
    {
        #region InputRequest

        public string UserId { get; set; }

        public decimal? Amount { get; set; }

        public string FacilityType { get; set; }

        public string BankAccount { get; set; }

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

        public static PayFacilityTransaction Create(InputRequest inputRequest)
        {
            return new PayFacilityTransaction
            {
                TransactionId = inputRequest.TransactionId,
                Amount = inputRequest.Amount,
                UserId = inputRequest.UserId,
                FacilityType = inputRequest.FacilityType,
                BankAccount = inputRequest.BankAccount
            };
        }
    }
}