using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Chakad.DigitalCheckBookRequest.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Chakad.DigitalCheckBookRequest.Builders.RequestModelBuilder
{
    public class SignDate : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("Sign.SignDate",c => RandomGenerator.StringMaker.Get(40))
                    })),

                     InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("Sign.SignDate",c => RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd HH:mm:ss"))
                    })),
                };

                return theoryData;
            }
        }
    }
}
