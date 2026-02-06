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
    internal class CardNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.CardNumber);

                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                    {
                        DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get()),
                    }),
                    new [] { propertyName }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                    {
                        DestructionSetting.Set(propertyName, c => null),
                    }),
                    new [] { propertyName }),

                    InputTest.Set(new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set(propertyName, c => string.Empty)
                    })
                    ,new [] { propertyName }),
                 };

                return theoryData;
            }
        }
    }
}
