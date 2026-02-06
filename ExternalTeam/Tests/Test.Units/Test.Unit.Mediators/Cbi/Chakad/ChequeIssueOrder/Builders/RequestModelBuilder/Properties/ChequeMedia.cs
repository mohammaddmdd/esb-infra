using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Builders.RequestModelBuilder.Properties
{
    public class ChequeMediaTest : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyPath = nameof(InputRequestTest.ChequeMedia);

                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ChequeMedia)}")
                    }),new[] { propertyPath })
                };

                return theoryData;
            }
        }
    }
}
