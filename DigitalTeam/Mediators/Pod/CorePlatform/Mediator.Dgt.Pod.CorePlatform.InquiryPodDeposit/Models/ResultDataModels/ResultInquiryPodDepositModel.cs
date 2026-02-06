using Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodDeposit.Models.ResultDataModels
{
    public class ResultInquiryPodDeposit
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public long? UserId { get; set; }

        public string Iban { get; set; }

        public string DepositNumber { get; set; }

        public string CardNumber { get; set; }

        public string CellphoneNumber { get; set; }

        public string PersonCode { get; set; }

        public string PasargadCustomerNumber { get; set; }

        public string AccountState { get; set; }

        public string CurrencyCode { get; set; }

        public long? DepositType { get; set; }

        public decimal? Amount { get; set; }

        public decimal? WithdrawableAmount { get; set; }

        public string DepositAccountNumber { get; set; }

        public bool? Withdrawable { get; set; }

        public bool? Depositable { get; set; }

        public List<ResultOwners> Owners { get; set; }

        public static ResultInquiryPodDeposit Create(ResponseInquiryPodDeposit data)
        {
            if (data == null)
                return null;

            return new ResultInquiryPodDeposit()
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                UserId = data.UserId,
                Iban = data.Sheba,
                DepositNumber = data.DepositNumber,
                CardNumber = data.CardNumber,
                CellphoneNumber = data.CellphoneNumber,
                PersonCode = data.NationalCode,
                PasargadCustomerNumber = data.PasargadCustomerNumber,
                AccountState = data.AccountState,
                CurrencyCode = data.CurrencyCode,
                DepositType = data.DepositType,
                DepositAccountNumber = data.DepositAccountNumber,
                Amount = data.Amount,
                WithdrawableAmount = data.WithdrawableAmount,
                Withdrawable = data.Withdrawable,
                Depositable = data.Depositable,
                Owners = data.Owners?.Select(ResultOwners.Create).ToList()
            };
        }
    }
}

