using System.Collections.Generic;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Mediator.Ex.In.Ahkam.AccountBlock.Order.Shared;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models;
using Xunit;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder.Properties
{
    internal class IsReal : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)AhkamRsCodeType.UnknownError },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.IsReal)}")
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.UnknownError },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.IsReal)}",c=>null)
                    })),
                };
                return theoryData;
            }
        }
    }
}
