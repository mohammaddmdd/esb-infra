using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.GetLoanInstallments.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidResponse()
                    }
                };

                return theoryData;
            }
        }

        #region PrivateMethods

        private static string BuildInvalidResponse()
        {
            return @"{""code"": ""0"",""message"": ""شما اجازه دسترسی به این تسهیلات ندارید.""}";
        }

        #endregion
    }
}
