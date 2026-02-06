using Mediator.In.Core.ReceiveInstallmentOffline.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Core.ReceiveInstallmentOffline
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowDataWithRequestModel
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyFileNumber(),
                   AddEmptyAccountNumber(),
                   AddEmptyAccountType(),
                   AddRequestWithoutAmount(),
                   AddEmptyTransactionId(),
                   AddInvalidAccountType(),
                 };
                return data;
            }
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }
        private static RequestModel AddEmptyFileNumber()
        {
            return new RequestModel
            {
                FileNumber = "",
                AccountNumber = "1.10.10011.1",
                AccountType = "DEPOSIT",
                Amount = 500,
                EffectiveDate = "",
                Location = "INTERNAL_LOAN_CREATE_LOCATION",
                TransactionId = "C5163-E81b30ae030724a9ba843c75a5397b7d1-20211205144641443-3337"
            };
        }
        private static RequestModel AddEmptyAccountNumber()
        {
            return new RequestModel
            {
                FileNumber = "1-5300-10012-1",
                AccountNumber = "",
                AccountType = "DEPOSIT",
                Amount = 500,
                EffectiveDate = "",
                Location = "INTERNAL_LOAN_CREATE_LOCATION",
                TransactionId = "C5163-E81b30ae030724a9ba843c75a5397b7d1-20211205144641443-3337"
            };
        }
        private static RequestModel AddEmptyAccountType()
        {
            return new RequestModel
            {
                FileNumber = "1-5300-10012-1",
                AccountNumber = "1.10.10011.1",
                AccountType = "",
                Amount = 500,
                EffectiveDate = "",
                Location = "INTERNAL_LOAN_CREATE_LOCATION",
                TransactionId = "C5163-E81b30ae030724a9ba843c75a5397b7d1-20211205144641443-3337"
            };
        }
        private static RequestModel AddRequestWithoutAmount()
        {
            return new RequestModel
            {
                FileNumber = "1-5300-10012-1",
                AccountNumber = "1.10.10011.1",
                AccountType = "DEPOSIT",
                EffectiveDate = "",
                Location = "INTERNAL_LOAN_CREATE_LOCATION",
                TransactionId = "C5163-E81b30ae030724a9ba843c75a5397b7d1-20211205144641443-3337"
            };
        }
        private static RequestModel AddEmptyTransactionId()
        {
            return new RequestModel
            {
                FileNumber = "1-5300-10012-1",
                AccountNumber = "1.10.10011.1",
                AccountType = "DEPOSIT",
                EffectiveDate = "",
                Location = "INTERNAL_LOAN_CREATE_LOCATION",
                TransactionId = ""
            };
        }
        private static RequestModel AddInvalidAccountType()
        {
            return new RequestModel
            {
                FileNumber = "1-5300-10012-1",
                AccountNumber = "1.10.10011.1",
                AccountType = "aa",
                Amount = 500,
                EffectiveDate = "",
                Location = "INTERNAL_LOAN_CREATE_LOCATION",
                TransactionId = "C5163-E81b30ae030724a9ba843c75a5397b7d1-20211205144641443-3337"
            };
        }
    }
}
