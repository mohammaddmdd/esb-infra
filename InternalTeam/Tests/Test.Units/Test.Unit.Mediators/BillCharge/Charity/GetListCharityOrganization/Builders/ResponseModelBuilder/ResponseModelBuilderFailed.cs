using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Builders.ResponseModelBuilder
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
                        RsCode = new[] { Test.Unit.Shared.Resources.ThirdParty.BillCharge._2.ToInt() },
                        RequestBody = BuildInvalidClientGuid()
                    },
                     new InputTest()
                    {
                        RsCode = new[] { Test.Unit.Shared.Resources.ThirdParty.BillCharge._2.ToInt() },
                        RequestBody = BuildInvalidTerminalType()
                    }
                }
                    ;
                return theoryData;
            }
        }

        #region PrivateMethods
        private static string BuildInvalidClientGuid()
        {
            return $@"{{""Guid"":""{RandomGenerator.StringMaker.Get()}"",""RsCode"":2,""Error"":""{RandomGenerator.StringMaker.Get()}""}}";
        }
        private static string BuildInvalidTerminalType()
        {
            return $@"{{""Guid"":""{RandomGenerator.StringMaker.Get()}"",""RsCode"":2,""Error"":""{RandomGenerator.StringMaker.Get()}""}}";
        }
        #endregion
    }
}