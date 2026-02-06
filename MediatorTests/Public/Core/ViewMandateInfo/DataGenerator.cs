using System;
using Mediator.In.Core.ViewMandateInfo.Models;
using Xunit;

namespace MediatorTests.Public.Core.ViewMandateInfo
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
                   AddEmptyMandateRequestId(),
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
        private static RequestModel AddEmptyMandateRequestId()
        {
            return new RequestModel
            {
                MandateRequestId = "",
            };
        }
        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                MandateRequestId = "1000",
            };
        }
    }
}
