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
    public class TerminalNumberInputModels : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.TerminalNumber)}")
                    }),new []{ nameof(InputRequestTest.TerminalNumber) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TerminalNumber)}", c => null)
                    }),new []{ nameof(InputRequestTest.TerminalNumber) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TerminalNumber)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.TerminalNumber) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TerminalNumber)}", c => RandomGenerator.StringMaker.Get(7))
                    }),new []{ nameof(InputRequestTest.TerminalNumber) }),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.TerminalNumber)}", c => RandomGenerator.StringMaker.Get(9))
                    }),new []{ nameof(InputRequestTest.TerminalNumber) })
                };

                return theoryData;
            }
        }
    }
}
