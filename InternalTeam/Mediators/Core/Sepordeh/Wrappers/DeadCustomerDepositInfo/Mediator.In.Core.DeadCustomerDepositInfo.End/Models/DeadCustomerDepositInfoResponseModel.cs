using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Collections.Generic;

namespace Mediator.In.Core.DeadCustomerDepositInfo.End.Models
{
    public class DeadCustomerDepositTransactionsInfoVO
    {
        public string RemainingTransaction { get; set; }
        public string TransactionAmount { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionTime { get; set; }
        public string TransactionAmontType { get; set; }
        public string SideNationalCode { get; set; }
        public string RsCode { get; set; }
        public string TransactionCode { get; set; }
        public otherValues OtherValues { get; set; }
        public string ErrorMessage { get; set; }
        public string ResponseTimeMillis { get; set; }
        public string RequestId { get; set; }
    }

    public class DeadCustomerDepositTransactionsInfoVOS
    {
        public List<DeadCustomerDepositTransactionsInfoVO> DeadCustomerDepositTransactionsInfoVO { get; set; }
    }

    public class DeadCustomerDepositsVO
    {
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string DepositType { get; set; }
        public string CurrentAmount { get; set; }
        public string CurrentWithdrawableAmount { get; set; }
        public DeadCustomerDepositTransactionsInfoVOS DeadCustomerDepositTransactionsInfoVOS { get; set; }
    }

    public class DeadCustomerDepositInfoList
    {
        public List<DeadCustomerDepositsVO> DeadCustomerDepositsVO { get; set; }
    }

    public class DeadCustomerDepositInfoResponseModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string DeathDate { get; set; }
        public string NationalCode { get; set; }
        public DeadCustomerDepositInfoList DeadCustomerDepositInfoList { get; set; }
        public string RsCode { get; set; }
        public string TransactionCode { get; set; }
        public string OtherValues { get; set; }
        public string ErrorMessage { get; set; }
        public string ResponseTimeMillis { get; set; }
        public string RequestDateTime { get; set; }
        public string ResponseDateTime { get; set; }
    }
}
