using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Ipg.HubShaparak.CardHolderInquirySyncStart.Builders.RequestModelBuilder.Properties
{
    public class AcceptorCodeInputModels : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.AcceptorCode)}")
                    }),new []{ nameof(InputRequestTest.AcceptorCode) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.AcceptorCode)}", c => null)
                    }),new []{ nameof(InputRequestTest.AcceptorCode) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.AcceptorCode)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.AcceptorCode) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.AcceptorCode)}", c => RandomGenerator.StringMaker.Get(14))
                    }),new []{ nameof(InputRequestTest.AcceptorCode) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.AcceptorCode)}", c => RandomGenerator.StringMaker.Get(16))
                    }),new []{ nameof(InputRequestTest.AcceptorCode) })
                };

                return theoryData;
            }
        }
    }
}
