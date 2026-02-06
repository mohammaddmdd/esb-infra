using Mediator.Core.GetSamCodeWithBranch;

namespace MediatorTests.Public.Core.GetSamCodeWithBranch
{
    internal class RequestModelBuilder
    {
        public RequestModel BuildNullOrEmptyParameterModel()
        {
            return BuildRandomModel("");
        }
        public RequestModel BuildInvalidModel()
        {
            return BuildRandomModel(Faker.RandomNumber.Next(0, 99).ToString());
        }
        public RequestModel BuildValidModel()
        {
            return BuildRandomModel(Faker.RandomNumber.Next(100, 900).ToString());
        }
        private RequestModel BuildRandomModel(string branchCode)
        {
            return new RequestModel
            {
                BranchCode = branchCode
            };
        }
    }
}