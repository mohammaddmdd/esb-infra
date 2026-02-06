using Mediator.In.Cms.GetOrganizationBatchChargeDescriptions.Models;
using Xunit;

namespace MediatorTests.Public.Cms.GetOrganizationBatchChargeDescriptions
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
                   AddWithoutOrganizationId(),
                   AddWithoutBatchId(),
                   AddWithoutFirstResult(),
                   AddWithoutMaxResult()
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
                OrganizationId = 1234,
                BatchId = 1234,
                FirstResult = 1,
                MaxResult = 9
            };
        }
        private static RequestModel AddWithoutOrganizationId()
        {
            return new RequestModel
            {
                CustomerNumber = "123",
                BatchId = 1234,
                FirstResult = 1,
                MaxResult = 9
            };
        }
        private static RequestModel AddWithoutBatchId()
        {
            return new RequestModel
            {
                CustomerNumber = "123",
                OrganizationId = 1234,
                FirstResult = 1,
                MaxResult = 9
            };
        }
        private static RequestModel AddWithoutFirstResult()
        {
            return new RequestModel
            {
                CustomerNumber = "123",
                OrganizationId = 1234,
                BatchId = 1234,
                MaxResult = 9
            };
        }

        private static RequestModel AddWithoutMaxResult()
        {
            return new RequestModel
            {
                CustomerNumber = "123",
                OrganizationId = 1234,
                BatchId = 1234,
                FirstResult = 1
            };
        }
    }
}
