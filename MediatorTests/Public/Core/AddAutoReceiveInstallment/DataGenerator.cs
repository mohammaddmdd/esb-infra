using Mediator.In.Core.AddAutoReceiveInstallment.Models;
using System.Collections.Generic;
using Xunit;

namespace MediatorTests.Public.Core.AddAutoReceiveInstallment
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
                   AddEmptyFileNumber(),
                   AddEmptyDepositNumbers(),
                   AddEmptyDepositNumbersMember()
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
                DepositNumbers = new List<string> { "1.10.10011.1", "1.10.10060.2" }
            };
        }
       
        private static RequestModel AddEmptyDepositNumbers()
        {
            return new RequestModel
            {
                FileNumber = "1-017017-33143-88",
                DepositNumbers = {}
            };
        }

        private static RequestModel AddEmptyDepositNumbersMember()
        {
            return new RequestModel
            {
                FileNumber = "1-017017-33143-88",
                DepositNumbers = new List<string> {""}
            };
        }

    }
}
