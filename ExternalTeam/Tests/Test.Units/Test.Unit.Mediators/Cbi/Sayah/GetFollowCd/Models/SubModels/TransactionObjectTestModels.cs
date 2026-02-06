using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using System;

namespace Test.Unit.Mediators.Cbi.Sayah.GetFollowCd.Models.SubModels
{
    [Serializable]
    public class TransactionObjectTest : TransactionObject
    {
        public bool IsSuccess { get; set; }
        public string ErrorCode { get; set; }
        public string Message { get; set; }
        #region Customer
        public string NationalCd { get; set; }
        public string LegalId { get; set; }
        public string ShahabCd { get; set; }
        #endregion
        #region Account
        public string BankCode { get; set; }
        public string AccountType { get; set; }
        public string ShebaId { get; set; }
        public string AccountNature { get; set; }
        public string AccountState { get; set; }
        public string OpenDate { get; set; }
        public string DepositType { get; set; }
        public string FollowCodeRequest { get; set; }
        #endregion
        #region Response
        public string FollowCodeResponse { get; set; }
        #endregion
        public static TransactionObjectTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null || inputRequest.Account == null || inputRequest.Customer == null) return null;
            return new TransactionObjectTest
            {
                AccountNature = inputRequest.Account.AccountNature,
                AccountState = inputRequest.Account.AccountState,
                AccountType = inputRequest.Account.AccountType,
                BankCode = inputRequest.Account.BankCode,
                DepositType = inputRequest.Account.DepositType,
                FollowCodeRequest = inputRequest.Account.FollowCode,
                LegalId = inputRequest.Customer.LegalId,
                NationalCd = inputRequest.Customer.NationalCd,
                OpenDate = inputRequest.Account.OpenDate,
                ShahabCd = inputRequest.Customer.ShahabCd,
                ShebaId = inputRequest.Account.ShebaId,
            };
        }
    }
}
