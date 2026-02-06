using System.Collections.Generic;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Mediator.Ex.In.Ahkam.AccountBlock.Order.Shared;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Models;
using Xunit;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockOrder.Builders.RequestModelBuilder.Properties
{
    internal class PersonType : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidPersonType },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonType)}",c=>RandomGenerator.IntegerMaker.Get(5, 9).ToString())
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidPersonType },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonType)}")
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidPersonType },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonType)}",c=>string.Empty)
                    })),
                    InputTest.Set(new [] { (int)AhkamRsCodeType.InvalidPersonType },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonType)}",c=>null)
                    })),
                };
                return theoryData;
            }
        }
    }
}
