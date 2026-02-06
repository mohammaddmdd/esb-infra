using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.In.Ahkam.AccountUnBlock.Order.Models;

namespace Test.Unit.Mediators.Internal.Core.AccountUnBlock.Siagh.AccountUnBlockOrder.Builders.RequestModelBuilder.Properties
{
    internal class PersonType : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidPersonType.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonType)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidPersonType.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonType)}" , c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidPersonType.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonType)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidPersonType.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonType)}", c => RandomGenerator.IntegerMaker.Get(5, 9).ToString())
                    })),
                };
                return theoryData;
            }
        }
    }
}