using Mediator.In.Cms.ChangeBranchCard.Models;
using Xunit;

namespace MediatorTests.Public.Cms.ChangeBranchCard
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
                   AddEmptyMainAccountNumber(),
                   AddEmptyOldBranchCode(),
                   AddEmptyNewBranchCode()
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

        private static RequestModel AddEmptyMainAccountNumber()
        {
            return new RequestModel
            {
                MainAccountNumber = "",
                OldBranchCode = "1",
                NewBranchCode = "201"
            };
        }

        private static RequestModel AddEmptyOldBranchCode()
        {
            return new RequestModel
            {
                MainAccountNumber = "1.9898.202118.2",
                OldBranchCode = "",
                NewBranchCode = "201"
            };
        }

        private static RequestModel AddEmptyNewBranchCode()
        {
            return new RequestModel
            {
                MainAccountNumber = "1.9898.202118.2",
                OldBranchCode = "1",
                NewBranchCode = ""
            };
        }
    }
}
