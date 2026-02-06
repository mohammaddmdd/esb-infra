using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Builders.RequestModelBuilder.Properties.InputSignerTestModels
{
    public class InputSignerTestSignerLegalStamp : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propertyPath = "SignersNationalCodelist[0].LegalStamp";

                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SignersNationalCodelist)}[0].LegalStamp")
                    }),new[] { propertyPath }),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SignersNationalCodelist)}[0].LegalStamp", c => RandomGenerator.IntegerMaker.Get(10,100))
                    }),new[] { propertyPath }),
                };

                return theoryData;
            }
        }
    }
}
