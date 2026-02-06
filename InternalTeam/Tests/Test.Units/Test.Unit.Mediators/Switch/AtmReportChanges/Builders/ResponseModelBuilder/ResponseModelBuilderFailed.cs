using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Switch.AtmReportChanges.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> OutFlowInValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidDateFormat()
                    },
                };
                return theoryData;
            }
        }

        public static TheoryData<InputTest> OutFlowTokenExpired
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest
                    {
                        RsCode = new[] { RsCodeResource.UnknownError.ToInt() },
                        RequestBody = BuildInvalidToken()
                    }
                };
                return theoryData;
            }
        }

        #region PrivateMethods
        private static string BuildInvalidDateFormat()
        {
            return $@"{{""Message"":""{RandomGenerator.StringMaker.Get()}"",""responseCode"":""7017""}}";
        }
        private static string BuildInvalidToken()
        {
            return "{\"responseCode\":\"2002\",\"data\":null,\"totalCount\":null}";
        }
        #endregion
    }
}
