using Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GeneratePaymentId.Models.ResultModels
{
    internal class ResultAccountInfo
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long? UserId { get; set; }

        public string Iban { get; set; }

        public string DepositNumber { get; set; }

        public string MobileNumber { get; set; }

        public string NationalCode { get; set; }

        public string PasargadCustomerNumber { get; set; }

        public string AccountState { get; set; }

        public string DepositAccountNumber { get; set; }

        public bool? Withdrawable { get; set; }

        public bool? Depositable { get; set; }

        internal static ResultAccountInfo Create(ResponseAccountInfo data)
        {
            if (data == null)
                return null;

            return new ResultAccountInfo()
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                UserId = data.UserId,
                Iban = data.Sheba,
                DepositNumber = data.DepositNumber,
                MobileNumber = data.CellphoneNumber,
                NationalCode = data.NationalCode,
                PasargadCustomerNumber = data.PasargadCustomerNumber,
                AccountState = data.AccountState,
                DepositAccountNumber = data.DepositAccountNumber,
                Withdrawable = data.Withdrawable,
                Depositable = data.Depositable
            };
        }
    }
}
