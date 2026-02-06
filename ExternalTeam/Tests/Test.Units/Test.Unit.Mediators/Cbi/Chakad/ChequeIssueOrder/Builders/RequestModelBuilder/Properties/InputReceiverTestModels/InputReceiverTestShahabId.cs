using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Builders.RequestModelBuilder.Properties.InputReceiverTestModels
{
    public class InputReceiverTestShahabId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyPath = "Receivers[0].ShahabId";

                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.Receivers)}[0].ShahabId", c => RandomGenerator.StringMaker.Get(17))
                    }),new[] { propertyPath }),
                };

                return theoryData;
            }
        }
    }
}
