using Mediator.In.ModernBanking.DisableMandate.Models;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.ModernBanking.DisableMandate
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
                   AddEmptyRecordVersion(),
                   AddEmptyUniqueNumber(),
                   AddNonNumericUniqueNumber(),
                   AddNonNumericRecordVersion(),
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
                UniqueNumber = "2220715001",
                RecordVersion = "18115"
            };
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }

        private static RequestModel AddEmptyRecordVersion()
        {
            return new RequestModel
            {
                UniqueNumber = "2220715001",
                RecordVersion = ""
            };
        }

        private static RequestModel AddEmptyUniqueNumber()
        {
            return new RequestModel
            {
                UniqueNumber = "",
                RecordVersion = "18115"
            };
        }

        private static RequestModel AddNonNumericUniqueNumber()
        {
            return new RequestModel
            {
                UniqueNumber = "a",
                RecordVersion = "18115"
            };
        }
        private static RequestModel AddNonNumericRecordVersion()
        {
            return new RequestModel
            {
                UniqueNumber = "2220715001",
                RecordVersion = "a"
            };
        }
    }
}
