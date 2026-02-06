using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.SendOtp.Models;

namespace Test.Unit.Mediators.Pod.Ipg.SendOtp.Builders.ResponseModelBuilders
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidSuccessModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.Error)}",c => RandomGenerator.StringMaker.Get()),
                         DestructionSetting.Set($"{nameof(Response.ErrorDescription)}",c => RandomGenerator.StringMaker.Get()),
                    }))
                };

                return theoryData;
            }
        }
    }
}
