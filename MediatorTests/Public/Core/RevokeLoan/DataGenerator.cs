using Mediator.In.Core.RevokeLoan.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Core.RevokeLoan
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
                   AddEmptyNumber(),
                   AddEmptyRevokeDescription(),
                   AddEmptyReasonCode(),

                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }
        private static RequestModel AddEmptyNumber()
        {
            return new RequestModel
            {
                Number = "",
                RevokeDescription = "Test",
                ReasonCode = "Test",
            };
        }
        private static RequestModel AddEmptyRevokeDescription()
        {
            return new RequestModel
            {
                Number = "Test",
                RevokeDescription = "",
                ReasonCode = "Test",
            };
        }
        private static RequestModel AddEmptyReasonCode()
        {
            return new RequestModel
            {
                Number = "Test",
                RevokeDescription = "Test",
                ReasonCode = "",
            };
        }
    }
}
