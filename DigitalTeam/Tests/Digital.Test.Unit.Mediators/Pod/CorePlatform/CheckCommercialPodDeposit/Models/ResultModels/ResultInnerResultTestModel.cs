using Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.CheckCommercialPodDeposit.Models.ResultModels
{
    internal class ResultInnerResultTest
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long? UserId { get; set; }

        public string Iban { get; set; }

        public string NationalCode { get; set; }

        public bool? Withdrawable { get; set; }

        public string AccountState { get; set; }

        public string DepositNumber { get; set; }

        public string MobileNumber { get; set; }

        public string PasargadCustomerNumber { get; set; }

        public string DepositAccountNumber { get; set; }

        public bool? Depositable { get; set; }

        public string DepositState { get; set; }

        public string DepositAccountNumberName { get; set; }

        public static ResultInnerResultTest Create(ResponseResultTest data)
        {
            if (data == null)
                return null;

            return new ResultInnerResultTest
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                UserId = data.UserId,
                Iban = data.Sheba,
                NationalCode = data.NationalCode,
                Withdrawable = data.Withdrawable,
                AccountState = data.AccountState,
                DepositNumber = data.DepositNumber,
                MobileNumber = data.CellphoneNumber,
                PasargadCustomerNumber = data.PasargadCustomerNumber,
                DepositAccountNumber = data.DepositAccountNumber,
                Depositable = data.Depositable,
                DepositState = data.DepositState,
                DepositAccountNumberName = data.DepositAccountNumberName
            };
        }
    }
}
