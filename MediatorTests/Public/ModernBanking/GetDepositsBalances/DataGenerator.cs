using Mediator.In.ModernBanking.GetDepositsBalances.Models;
using System.Collections.Generic;
using Xunit;

namespace MediatorTests.Public.ModernBanking.GetDepositsBalances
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
                   AddEmptyDepositNumbers()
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

        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                DepositNumbers = new List<string> { "1.10.2020.15" }
            };
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }

        private static RequestModel AddEmptyDepositNumbers()
        {
            return new RequestModel
            {
                DepositNumbers = new List<string>()
            };
        }
    }
}
