using System.Collections.Generic;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Models;

namespace Test.Unit.Mediators.Cbi.Simata.FinalizePublishRequestPromissory.Builders.ResponseModelBuilder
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
                         DestructionSetting.Set($"resCode", c => -499),
                         DestructionSetting.Set($"resMessage", c => "نوع داده اقلام ارسال شده معتبر نیست. به سند راهنما رجوع کنید"),
                         DestructionSetting.Set($"info", c => null),
                    }))
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringUnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },
                    DestructionHelper.DestructJson(StringValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"resCode", c => -499),
                         DestructionSetting.Set($"resMessage", c => "نوع داده اقلام ارسال شده معتبر نیست. به سند راهنما رجوع کنید"),
                         DestructionSetting.Set($"info", c => null),
                    }))
                };

                return theoryData;
            }
        }
    }
}
