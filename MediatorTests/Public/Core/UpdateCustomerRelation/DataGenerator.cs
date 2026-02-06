using Mediator.In.Core.UpdateCustomerRelation.Models;
using Xunit;

namespace MediatorTests.Public.Core.UpdateCustomerRelation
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
                   AddEmptyRelatedCustomerNumber(),
                   AddNonNumericRelatedCustomerNumber(),
                   AddEmptyRelationType(),
                   AddNonNumericRelationType(),
                   AddNonNumericSharePercent(),
                   AddNonPersianDateTimeStartDate(),
                   AddNonPersianDateTimeEndDate(),
                   AddNonNumericVotingRights(),
                   AddNonNumericManualId(),
                   AddNonNumericProxyNumber()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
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

        private static RequestModel AddNonNumericSharePercent()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "2",
                RelatedCustomerNumber = "3",
                SharePercent="abcd"
            };
        }

        private static RequestModel AddNonPersianDateTimeStartDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "2",
                RelatedCustomerNumber = "3",
                StartDate = "1400/15/03",
                EndDate = "1400/05/03"
            };
        }

        private static RequestModel AddNonPersianDateTimeEndDate()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "2",
                RelatedCustomerNumber = "3",
                StartDate = "1400/05/03",
                EndDate = "1400/15/03"
            };
        }

        private static RequestModel AddNonNumericVotingRights()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "2",
                RelatedCustomerNumber = "3",
                VotingRights = "abcd"
            };
        }

        private static RequestModel AddNonNumericManualId()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "2",
                RelatedCustomerNumber = "3",
                ManualId = "abcd"
            };
        }

        private static RequestModel AddNonNumericProxyNumber()
        {
            return new RequestModel
            {
                CustomerNumber = "1",
                RelationType = "2",
                RelatedCustomerNumber = "3",
                ProxyNumber = "abcd"
            };
        }
    }
}
