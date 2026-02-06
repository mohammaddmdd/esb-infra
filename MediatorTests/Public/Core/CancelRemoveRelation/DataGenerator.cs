using Xunit;
using Mediator.In.Core.DeleteCustomerRelation.Models;
using System;

namespace MediatorTests.Public.Core.DeleteCustomerRelation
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
                   AddNonNumericCustomerNumber(),
                   AddEmptyRelationType(),
                   AddNonNumericRelationType(),
                   AddEmptyRelatedCustomerNumber(),
                   AddNonNumericRelatedCustomerNumber()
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
                RelationType = "1",
                RelatedCustomerNumber = "2"
            };
        }
        private static RequestModel AddNonNumericCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "abcd",
                RelationType = "1",
                RelatedCustomerNumber = "2"
            };
        }
        private static RequestModel AddEmptyRelationType()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "",
                RelatedCustomerNumber = "2"
            };
        }
        private static RequestModel AddNonNumericRelationType()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "abcd",
                RelatedCustomerNumber = "2"
            };
        }
        private static RequestModel AddEmptyRelatedCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "1",
                RelatedCustomerNumber = ""
            };
        }
        private static RequestModel AddNonNumericRelatedCustomerNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "2",
                RelatedCustomerNumber = "abcd"
            };
        }
    }
}
