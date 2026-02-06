using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.SabteAsnad.GetLatestInfo.Models.ResponseModels
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidResponse
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                     {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidValidResponse()
                    }
                };

                return theoryData;
            }
        }

        private static string BuildInvalidValidResponse()
        {
            return $@"";
        }
    }
}
