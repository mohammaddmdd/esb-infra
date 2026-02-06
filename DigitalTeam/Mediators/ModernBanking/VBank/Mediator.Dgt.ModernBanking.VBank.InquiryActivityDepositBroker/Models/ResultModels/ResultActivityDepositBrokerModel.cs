using Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models.ResponseModels;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models.ResultModels
{
    public class ResultActivityDepositBroker
    {
        public long? UniqueNumber { get; set; }

        public string DepositNumber { get; set; }

        public string Iban { get; set; }

        public string NationalCode { get; set; }

        public long? Status { get; set; }

        public long? BrokerPermission { get; set; }

        public string ActionNumber { get; set; }

        public long? Action { get; set; }

        public string TransactionId { get; set; }

        public string ActionTime { get; set; }

        public decimal? Amount { get; set; }

        public string Description { get; set; }

        public static ResultActivityDepositBroker Create(ResponseActivityDepositBroker data)
        {
            if (data == null)
                return null;

            return new ResultActivityDepositBroker()
            {
                UniqueNumber = data.UniqueNumber,
                DepositNumber = data.DepositNumber,
                Iban = data.Iban,
                NationalCode = data.NationalCode,
                Status = data.Status,
                BrokerPermission = data.BrokerPermission,
                ActionNumber = data.ActionNumber,
                Action = data.Action,
                TransactionId = data.TransactionId,
                ActionTime = data.ActionTime,
                Amount = data.Amount,
                Description = data.Description,
            };
        }
    }
}
