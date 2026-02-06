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
    public class LegalStamp : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {  
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("Sign.LegalStamp")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("Sign.LegalStamp",c => null)
                    })),

                     InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set("Sign.LegalStamp",c => RandomGenerator.IntegerMaker.Get(11,50))
                    })),
                };

                return theoryData;
            }
        }
    }
}
