using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Models;

namespace Test.Unit.Mediators.Cbi.Harim.GeneralV2.Builders.RequestModel.Properties
{

    internal class CardNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(
                         new [] { RsCodeResource.CardNumberNotEntered.ToSafeInt() },
                         DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                         {
                             DestructionSetting.Set($"{nameof(InputRequestTest.CardNumber)}",c=>string.Empty)
                         })
                    )
                };
                return theoryData;
            }
        }
        public static TheoryData<InputTest> TavonTosanValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(
                         new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                         DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                         {
                             DestructionSetting.Set($"{nameof(InputRequestTest.CardNumber)}",c=>$"50290819{12345678}")
                         })
                    )
                };
                return theoryData;
            }
        }
    }
}
