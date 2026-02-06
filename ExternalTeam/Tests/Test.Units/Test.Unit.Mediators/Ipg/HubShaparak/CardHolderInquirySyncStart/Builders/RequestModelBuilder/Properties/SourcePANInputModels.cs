using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Models;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Builders.RequestModelBuilder.Properties
{
    public class SourcePANInputModels:BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.SourcePAN)}")
                    }),new []{ nameof(InputRequestTest.SourcePAN) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SourcePAN)}", c => null)
                    }),new []{ nameof(InputRequestTest.SourcePAN) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SourcePAN)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.SourcePAN) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SourcePAN)}", c => RandomGenerator.StringMaker.Get(15))
                    }),new []{ nameof(InputRequestTest.SourcePAN) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SourcePAN)}", c => RandomGenerator.StringMaker.Get(20))
                    }),new []{ nameof(InputRequestTest.SourcePAN) })
                };

                return theoryData;
            }
        }
    }
}
