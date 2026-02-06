using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Harim.GeneralV2.Models;

namespace Test.Unit.Mediators.Cbi.Harim.GeneralV2.Builders.RequestModel.Properties
{
    internal class PayeeCard : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(
                         new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                         DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                         {
                             DestructionSetting.Set($"{nameof(InputRequestTest.PayeeCard)}"),
                             DestructionSetting.Set($"{nameof(InputRequestTest.Action)}",c=>"46")
                         })
                    ),
                     InputTest.Set(
                         new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                         DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                         {
                             DestructionSetting.Set($"{nameof(InputRequestTest.PayeeCard)}",c=>null),
                             DestructionSetting.Set($"{nameof(InputRequestTest.Action)}",c=>"46")
                         })
                    ),
                     InputTest.Set(
                         new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                         DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                         {
                             DestructionSetting.Set($"{nameof(InputRequestTest.PayeeCard)}",c=>string.Empty),
                             DestructionSetting.Set($"{nameof(InputRequestTest.Action)}",c=>"46")
                         })
                    )
                };
                return theoryData;
            }
        }
    }
}
