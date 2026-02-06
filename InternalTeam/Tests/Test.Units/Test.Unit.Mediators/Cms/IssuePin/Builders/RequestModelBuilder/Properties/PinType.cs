using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Cms.IssuePin.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.IssuePin.Builders.RequestModelBuilder.Properties
{
    internal class PinType : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.PinType);

                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                    {
                        DestructionSetting.Set(propertyName, c => RandomGenerator.IntegerMaker.Get(4,9)),
                        DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get()),
                        DestructionSetting.Set(propertyName, c => string.Empty),
                        DestructionSetting.Set(propertyName, c => null),
                    }),
                    new [] { propertyName }),
                 };

                return theoryData;
            }
        }
    }
}
