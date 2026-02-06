using Mediator.Ex.Hoda.StartAuth.Models;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Hoda.StartAuth.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder: BaseResponseModelBuilder
    {        
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidSuccessModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(HodaResponse.Status)}",c=>RandomGenerator.StringMaker.Get()),
                    })),

                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidSuccessModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(HodaResponse.Payload)}",c=>null),
                    })),

                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidFailedModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(HodaResponse.Status)}",c=>RandomGenerator.StringMaker.Get()),
                    }))
                };

                return theoryData;
            }
        }        
    }
}
