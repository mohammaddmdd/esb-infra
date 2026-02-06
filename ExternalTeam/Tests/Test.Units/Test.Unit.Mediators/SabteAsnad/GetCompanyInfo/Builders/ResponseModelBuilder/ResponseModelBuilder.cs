using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.SabtService.GetCompanyInfo.Models;


namespace Test.Unit.Mediators.SabteAsnad.GetCompanyInfo.Builders.ResponseModelBuilder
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
                         DestructionSetting.Set($"{nameof(Response.SSAAResponse)}", c => null),
                         DestructionSetting.Set("CBIResponse.error", c => "هیچ درخواست تاسیسی با شماره پیگیری 26761342082929351992 یافت نشد"),
                         DestructionSetting.Set($"CBIResponse.respCode", c => 3),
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
                         DestructionSetting.Set($"{nameof(Response.SSAAResponse)}", c => null),
                         DestructionSetting.Set("CBIResponse.error", c => "هیچ درخواست تاسیسی با شماره پیگیری 26761342082929351992 یافت نشد"),
                         DestructionSetting.Set($"CBIResponse.respCode", c => 3),
                    }))
                };

                return theoryData;
            }
        }
    }
}