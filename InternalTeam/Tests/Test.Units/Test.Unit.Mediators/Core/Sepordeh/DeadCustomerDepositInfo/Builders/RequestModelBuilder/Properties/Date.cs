using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.DeadCustomerDepositInfo.Builders.RequestModelBuilder.Properties
{
    public class Date : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.Date);
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(
                        new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        new [] { propertyName }),

                    InputTest.Set(
                        new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => null) }),
                        new [] { propertyName }),

                    InputTest.Set(
                        new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                        DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => string.Empty) }),
                        new [] { propertyName }),

                    InputTest.Set(
                        new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get()) }),
                        new [] { propertyName })
                 };

                return theoryData;
            }
        }
    }
}
