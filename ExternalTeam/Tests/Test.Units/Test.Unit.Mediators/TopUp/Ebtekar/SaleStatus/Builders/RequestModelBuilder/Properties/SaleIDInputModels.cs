using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models;

namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Builders.RequestModelBuilder.Properties
{
    public class SaleIDInputModels : BaseRequestModelBuilder
    {       
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SaleID)}")
                    }),new []{ nameof(InputRequestTest.SaleID) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SaleID)}", c => null)
                    }),new []{ nameof(InputRequestTest.SaleID) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.SaleID)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.SaleID) }),

                };

                return theoryData;
            }
        }
    }
}
