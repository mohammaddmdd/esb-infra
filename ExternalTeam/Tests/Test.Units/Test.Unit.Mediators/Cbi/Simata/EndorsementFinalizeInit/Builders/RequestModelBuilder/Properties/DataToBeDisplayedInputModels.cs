using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeInit.Models;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementFinalizeInit.Builders.RequestModelBuilder.Properties
{
    public class DataToBeDisplayedInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.DataToBeDisplayed)}")
                    }),new []{ nameof(InputRequestTest.DataToBeDisplayed) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.DataToBeDisplayed)}", c => null)
                    }),new []{ nameof(InputRequestTest.DataToBeDisplayed) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.DataToBeDisplayed)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.DataToBeDisplayed) })
                };

                return theoryData;
            }
        }
    }
}
