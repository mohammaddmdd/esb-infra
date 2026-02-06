using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.IssuePin.Builders.ResponseModelBuilder
{
    internal class ResponseModelBuilderFailed
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidCardNumber.ToInt() }, BuildInvalidModel()),
                };
            }
        }

        private static string BuildInvalidModel()
        {
            return $@"<com.fanap.cms.service.valueobjects.request.IssuePinResponseVO>
  <rsCode>InvalidInputData</rsCode>
  <inputData>CardPAN</inputData>
  <message>{RandomGenerator.StringMaker.Get()}</message>
  <coreRSCode></coreRSCode>
</com.fanap.cms.service.valueobjects.request.IssuePinResponseVO>";
        }
    }
}
