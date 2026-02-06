using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.UpdateDDCO.Builders.RequestModelBuilder.Properties
{
    public class OptionalRequestCollectionDate : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.RequestCollectionDate);
                var rsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() };
                var extraData = new[] { propertyName };

                return new TheoryData<InputTest>
                {
                    new InputTest
                    {
                        RsCode = rsCode,
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        ExtraData = extraData
                    },

                    new InputTest
                    {
                        RsCode = rsCode,
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => string.Empty) }),
                        ExtraData = extraData
                    },

                    new InputTest
                    {
                        RsCode = rsCode,
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => null) }),
                        ExtraData = extraData
                    },

                    new InputTest
                    {
                        RsCode = rsCode,
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => "empty") }),
                        ExtraData = extraData
                    }
                };
            }
        }

        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.RequestCollectionDate);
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
