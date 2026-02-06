using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Safteh.PublishRequestPromissory.Models;

namespace Test.Unit.Mediators.Cbi.Simata.PublishRequestPromissory.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder : BaseResponseModelBuilder
    {
        public static TheoryData<InputTest> UnsuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidNationalCode.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.ResCode)}", c => -30500),
                         DestructionSetting.Set($"{nameof(Response.ResMessage)}", c => "شماره ملی پذیرنده صحیح نمی‌باشد"),
                         DestructionSetting.Set($"{nameof(Response.Info)}", c => null),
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
                     InputTest.Set(new [] { RsCodeResource.InvalidNationalCode.ToSafeInt() },
                    DestructionHelper.DestructJson(StringValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(Response.ResCode)}", c => -30500),
                         DestructionSetting.Set($"{nameof(Response.ResMessage)}", c => "شماره ملی پذیرنده صحیح نمی‌باشد"),
                         DestructionSetting.Set($"{nameof(Response.Info)}", c => null),
                    }))
                };

                return theoryData;
            }
        }
    }
}