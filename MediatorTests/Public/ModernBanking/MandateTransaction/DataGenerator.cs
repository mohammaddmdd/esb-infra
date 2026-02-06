using Mediator.In.ModernBanking.MandateTransaction.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.MandateTransaction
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
                   AddEmptyMandateUniqueNumber(),
                   AddEmptyDepositNumber(),
                   AddEmptyBillId(), 
                   AddEmptyAmount(),
                   AddNonNumericMandateUniqueNumber(),
                   AddNonNumericBillId(),
                   AddNonNumericAmount(),
                };
                return data;
            }
        }
        public static TheoryData<RequestModel> ExceptionInFlowForHeader
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddModel(),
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
        private static RequestModel AddEmptyMandateUniqueNumber()
        {
            return new RequestModel
            {
               BillId= "92",
               DepositNumber= "1.1121.10231.1",
               Amount = "1",
            };
        }
        private static RequestModel AddEmptyBillId()
        {
            return new RequestModel
            {
                MandateUniqueNumber = "2290841001",
                DepositNumber = "1.1121.10231.1",
                Amount = "1",
            };
        }
        private static RequestModel AddEmptyDepositNumber()
        {
            return new RequestModel
            {
                MandateUniqueNumber = "2290841001",
                BillId = "92",
                Amount = "1",
            };
        }
        private static RequestModel AddEmptyAmount()
        {
            return new RequestModel
            {
                MandateUniqueNumber = "2290841001",
                BillId = "92",
                DepositNumber = "1.1121.10231.1",
            };
        }
        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                MandateUniqueNumber = "2290841001",
                BillId = "92",
                DepositNumber = "1.1121.10231.1",
                Amount = "1",
            };
        }
        private static RequestModel AddNonNumericMandateUniqueNumber()
        {
            return new RequestModel
            {
                MandateUniqueNumber = "a",
                BillId = "92",
                DepositNumber = "1.1121.10231.1",
                Amount = "1",
            };
        }
        private static RequestModel AddNonNumericBillId()
        {
            return new RequestModel
            {
                MandateUniqueNumber = "2290841001",
                BillId = "a",
                DepositNumber = "1.1121.10231.1",
                Amount = "1",
            };
        }
        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                MandateUniqueNumber = "2290841001",
                BillId = "92",
                DepositNumber = "1.1121.10231.1",
                Amount = "a",
            };
        } 
    }
}

