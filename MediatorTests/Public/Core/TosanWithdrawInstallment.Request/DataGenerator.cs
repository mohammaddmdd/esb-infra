using Mediator.In.Core.TosanWithdrawInstallment.Request.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Core.TosanWithdrawInstallment.Request
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddModelWithoutAmount(),
                   AddEmptyAccountNumber(),
                   AddEmptyTransactionId(),
                   AddEmptyBranchCode(),
                   AddEmptyBankCode(),
                   AddNotFoundBranchCode(),
                };
                return data;
            }
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }
        private static RequestModel AddModelWithoutAmount()
        {
            return new RequestModel
            {
                AccountNumber = "123",
                TransactionId = "123",
                BranchCode = "123",
                BankCode = "123",
            };
        }
        private static RequestModel AddEmptyAccountNumber()
        {
            return new RequestModel
            {
                Amount = 1,
                AccountNumber = "",
                TransactionId = "123",
                BranchCode = "123",
                BankCode = "123",
            };
        }
        private static RequestModel AddEmptyTransactionId()
        {
            return new RequestModel
            {
                Amount = 1,
                AccountNumber = "123",
                TransactionId = "",
                BranchCode = "123",
                BankCode = "123",
            };
        }
        private static RequestModel AddEmptyBranchCode()
        {
            return new RequestModel
            {
                Amount = 1,
                AccountNumber = "123",
                TransactionId = "123",
                BranchCode = "",
                BankCode = "123",
            };
        }
        private static RequestModel AddEmptyBankCode()
        {
            return new RequestModel
            {
                Amount = 1,
                AccountNumber = "123",
                TransactionId = "",
                BranchCode = "123",
                BankCode = "",
            };
        }
        private static RequestModel AddNotFoundBranchCode()
        {
            return new RequestModel
            {
                Amount = 1,
                AccountNumber = "123",
                TransactionId = "123",
                BranchCode = "1111",
                BankCode = "123",
            };
        }


    }
}
