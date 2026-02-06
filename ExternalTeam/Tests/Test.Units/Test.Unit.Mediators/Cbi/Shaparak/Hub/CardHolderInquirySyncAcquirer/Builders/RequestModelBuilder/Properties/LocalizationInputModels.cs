using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.CardHolderInquirySyncAcquirer.Builders.RequestModelBuilder.Properties
{
    public class LocalizationInputModels : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequestTest.Localization)}")
                    }),new []{ nameof(InputRequestTest.Localization) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.Localization)}", c => null)
                    }),new []{ nameof(InputRequestTest.Localization) })                                     
                };

                return theoryData;
            }
        }
    }
}
