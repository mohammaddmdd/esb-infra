using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Tashilat.SearchLoanIB1.Builders.RequestModelBuilder.Properties
{
    public class FirstIndex :BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTestModel.FirstIndex);
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>RandomGenerator.StringMaker.Get())
                    }),new [] { propertyName })

                 };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var propertyName = nameof(InputRequestTestModel.FirstIndex);
                var theoryData = new TheoryData<InputTest>()
                {
                      InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    }),new [] { propertyName }),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>string.Empty)
                    }),new [] { propertyName }),
                     InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>null)
                    }),new [] { propertyName })
                 };

                return theoryData;
            }
        }
    }
}
