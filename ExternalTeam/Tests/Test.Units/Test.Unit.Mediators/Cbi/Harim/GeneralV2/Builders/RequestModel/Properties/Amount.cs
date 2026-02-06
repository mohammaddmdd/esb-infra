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
    internal class Amount : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(
                         new [] { RsCodeResource.InvalidInputAmount.ToSafeInt() },
                         DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                         {
                             DestructionSetting.Set($"{nameof(InputRequestTest.Amount)}",c=>RandomGenerator.IntegerMaker.Get(100,200)),
                             DestructionSetting.Set($"{nameof(InputRequestTest.Action)}",c=>"31")
                         })
                    )
                };
                return theoryData;
            }
        }
    }
}
