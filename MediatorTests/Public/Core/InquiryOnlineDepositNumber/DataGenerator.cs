using System;
using Mediator.In.Core.InquiryOnlineDepositNumber.Models;
using Xunit;

namespace MediatorTests.Public.Core.InquiryOnlineDepositNumber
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
                   AddEmptyCustomerNumber(),
                   AddNotNumricCustomerNumberd(),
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
        private static RequestModel AddEmptyCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "",
            };
        }
        private static RequestModel AddModel()
        {
            return new RequestModel
            {
                CustomerNumber = "21",
            };
        }
        private static RequestModel AddNotNumricCustomerNumberd()
        {
            return new RequestModel
            {
                CustomerNumber = "gg",
            };
        }
    }
}