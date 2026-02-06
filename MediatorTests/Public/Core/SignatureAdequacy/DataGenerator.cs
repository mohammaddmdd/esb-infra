using Mediator.In.Core.SignatureAdequacy.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Core.SignatureAdequacy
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
                   AddEmptyDepositNumberOrIban(),
                   AddNonNumericAmount()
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
        private static RequestModel AddEmptyDepositNumberOrIban()
        {
            return new RequestModel
            {
                DepositNumberOrIban = ""
            };
        }
        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                DepositNumberOrIban = "IR110570000101000015008034",
                Amount = "ABC2"
            };
        }
    }
}
