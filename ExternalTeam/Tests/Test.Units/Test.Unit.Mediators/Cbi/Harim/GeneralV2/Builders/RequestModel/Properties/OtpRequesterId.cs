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
    public class OtpRequesterId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(
                         new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                         DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                         {
                             DestructionSetting.Set($"{nameof(InputRequestTest.OtpRequesterId)}",c=>RandomGenerator.StringMaker.GetNumeric(9))
                         })
                    )
                };
                return theoryData;
            }
        }
    }
}
