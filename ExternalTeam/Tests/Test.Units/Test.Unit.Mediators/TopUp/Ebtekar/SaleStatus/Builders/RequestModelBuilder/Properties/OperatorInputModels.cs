using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Models;

namespace Test.Unit.Mediators.TopUp.Ebtekar.SaleStatus.Builders.RequestModelBuilder.Properties
{
    public class OperatorInputModels : BaseRequestModelBuilder
    {       
        public static TheoryData<InputTest> ValidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.Operator)}")
                    }),new []{ nameof(InputRequestTest.Operator) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.Operator)}", c => null)
                    }),new []{ nameof(InputRequestTest.Operator) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.Operator)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.Operator) }),

                };

                return theoryData;
            }
        }
    }
}
