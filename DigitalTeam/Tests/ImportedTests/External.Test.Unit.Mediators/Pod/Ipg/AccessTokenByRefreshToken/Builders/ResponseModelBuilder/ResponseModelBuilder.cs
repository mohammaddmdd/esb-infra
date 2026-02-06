using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.PodIpg.AccessTokenByRefreshToken.Models;

namespace Test.Unit.Mediators.Pod.Ipg.AccessTokenByRefreshToken.Builders.ResponseModelBuilder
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
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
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
