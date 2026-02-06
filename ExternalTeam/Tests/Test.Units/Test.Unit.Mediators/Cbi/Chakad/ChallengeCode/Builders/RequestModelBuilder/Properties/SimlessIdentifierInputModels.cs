using System;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Chakad.ChallengeCode.Builders.RequestModelBuilder.Properties
{
    public class SimlessIdentifierInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheories
        {
            get
            {
                var propertyName = "SimlessIdentifier";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get(257))
                    }),new []{ propertyName }),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> ValidTheories
        {
            get
            {
                var propertyName = "SimlessIdentifier";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt(), RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => null)
                    }),new []{ propertyName }),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt(), RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => string.Empty)
                    }),new []{ propertyName }),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    }),new []{ propertyName }),
                };

                return theoryData;
            }
        }
    }
}
