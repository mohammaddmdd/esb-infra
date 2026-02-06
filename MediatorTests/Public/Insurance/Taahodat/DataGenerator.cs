using Mediator.In.Insurance.Taahodat.Models;
using Xunit;

namespace MediatorTests.Public.Insurance.Taahodat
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
                   AddOutOfRangeCommitmentType()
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

        private static RequestModel AddOutOfRangeCommitmentType()
        {
            return new RequestModel
            {
                CommitmentType = 0
            };
        }
    }
}
