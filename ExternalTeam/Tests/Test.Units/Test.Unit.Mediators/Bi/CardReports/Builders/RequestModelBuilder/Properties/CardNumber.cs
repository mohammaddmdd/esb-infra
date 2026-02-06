using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Bi.CardReports.Models;

namespace Test.Unit.Mediators.Bi.CardReports.Builders.RequestModelBuilder.Properties
{
    public class CardNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {

                    InputTest.Set(new [] { RsCodeResource.InvalidCardLength.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.CardNumber)}",c=>RandomGenerator.StringMaker.GetNumeric(10)),
                    })),
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.CardNumber)}",c=>RandomGenerator.StringMaker.Get()),
                    })),
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },DestructionMethod(string.Empty)),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },DestructionMethod()),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.CardNumber)}")
                    })),
                };
                return theoryData;
            }
        }

        private static string DestructionMethod(object destructType = null)
        {
            var PropertyName = nameof(InputRequest.CardNumber);
            return DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{PropertyName}",c=>destructType)
                    });
        }
    }
}
