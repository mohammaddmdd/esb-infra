using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Builders.RequestModelBuilder.Properties
{
    public class IranianPARInputModels:BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.IranianPAR)}")
                    }),new []{ nameof(InputRequestTest.IranianPAR) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.IranianPAR)}", c => null)
                    }),new []{ nameof(InputRequestTest.IranianPAR) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.IranianPAR)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.IranianPAR) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.IranianPAR)}", c => RandomGenerator.StringMaker.Get(30))
                    }),new []{ nameof(InputRequestTest.IranianPAR) })
                };

                return theoryData;
            }
        }
    }
}
