using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Safteh.MyPromissoryInquery.Models.ResponseModels;

namespace Test.Unit.Mediators.Cbi.Simata.MyPromissoryInquery.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> UnsuccessfulModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.ResCode)}", c => 3623),
                         DestructionSetting.Set($"{nameof(Response.ResMessage)}", c => RandomGenerator.StringMaker.Get()),
                         DestructionSetting.Set($"{nameof(Response.Info)}", c => null),
                    }))
                };

                return theoryData;
            }
        }
    }
}
