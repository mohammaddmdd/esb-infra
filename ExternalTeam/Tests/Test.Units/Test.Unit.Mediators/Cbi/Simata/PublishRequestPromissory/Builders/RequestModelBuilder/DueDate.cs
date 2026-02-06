using Mediator.Ex.Safteh.PublishRequestPromissory.Models;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Simata.PublishRequestPromissory.Builders.RequestModelBuilder
{
    public class DueDate : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.DueDate)}", c=>RandomGenerator.StringMaker.GetPerisanDateTime("yyyy-MM-dd"))
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.DueDate)}", c=>RandomGenerator.StringMaker.Get())
                    })),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringInvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructJson(StringValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.DueDate)}", c=>RandomGenerator.StringMaker.GetPerisanDateTime("yyyy-MM-dd"))
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructJson(StringValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.DueDate)}", c=>RandomGenerator.StringMaker.Get())
                    })),
                };

                return theoryData;
            }
        }
    }
}
