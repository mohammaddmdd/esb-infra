using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.PayaSatna.SearchPayaDetails.Builders.RequestModelBuilder.Properties
{
    public class OptionalToTransactionDate : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var propertyName = nameof(InputRequestTest.ToTransactionDate);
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

        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTest.ToTransactionDate);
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
    }
}
